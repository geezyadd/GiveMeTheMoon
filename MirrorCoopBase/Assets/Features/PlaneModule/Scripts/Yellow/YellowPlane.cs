using System;
using System.Collections;
using System.Collections.Generic;
using Features.DiveModule.FarRocks;
using Features.FloatingControllerModule;
using Features.GameCoreModule.Contracts;
using Features.GrappleModule;
using Mirror;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace Features.PlaneModule.Yellow {
    // The yellow plane nobody flies: once it only passes the crew's platform, fast and far off (ServerFlyIntro); then it passes slowly, flies around the cartridge's
    // island until its players are ready and takes them back (YellowPlaneStay). Whoever hooks it is taken onto its top (RopeTop) and
    // walks there (it is a carrier). This object stays on the platform, only the plane under it moves; every peer moves its own by the time,
    // each physics step before its riders.
    [DefaultExecutionOrder(-200)]
    public sealed class YellowPlane : NetworkBehaviour, ICarrier {
        // How its clock keeps to the server's (SmoothServerClock).
        private const float ClockMaxRateChange = 0.05f;
        private const float ClockCatchUpPerSecond = 1f;
        private const float ClockJumpGap = 0.5f;
        // Gone, it goes on this long as a carrier only, so its riders get its speed as they leave it.
        private const float LeavingSeconds = 0.5f;
        // It speeds up this long after the server says so, so that every peer has heard of it.
        private const float SpeedUpDelay = 0.4f;

        [Tooltip("The plane itself, off between its flights.")]
        [SerializeField] private Transform _plane;
        [SerializeField] private Rigidbody _body;
        [SerializeField] private RopeHandle _ropeHandle;

        [Tooltip("Where it takes whoever rides it.")]
        [SerializeField] private Transform _island;
        [Tooltip("What it flies around.")]
        [SerializeField] private LayerMask _solid;

        [SyncVar(hook = nameof(OnPassChanged))] private YellowPlanePass _pass;

        private PlaneConfiguration _configuration;
        private DiveFarRockModel _farRocks;
        private YellowPlaneRoute _route;
        private SmoothServerClock _clock;
        private PlaneDissolve _dissolve;
        private Collider[] _colliders;
        // Server only.
        private Coroutine _planning;
        private YellowPlaneCircle _circle;
        private bool _isPassingToIsland;

        public bool IsInSight => _plane.gameObject.activeSelf;
        public Vector3 IslandPosition => _island.position;
        public bool IsFlying => _planning != null || _plane.gameObject.activeSelf || (_pass.IsOn && Seconds < FlightSeconds);

        public bool IsIntro => IsInSight && _pass.IsIntro;
        public bool IsVanishing { get; private set; }

        // On the server: it passes the shop slowly for whoever wants on, and neither speeds up nor vanishes yet.
        public bool IsTakingAboard => _planning == null && IsInSight && _isPassingToIsland;
        public float MetersPastPlatform => Meters - _configuration.Yellow.MetersBefore;

        // It has got to its circle around the island and stays on it.
        public bool IsCircling => _planning == null && _route is { IsEndless: true } && Seconds < FlightSeconds && Meters >= _route.CircleStart;

        public uint CarrierId => netId;
        public Pose PoseBefore { get; private set; }
        public Pose PoseNow { get; private set; }
        public Quaternion DrawnRotation => _plane.rotation;
        public Vector3 DrawnPosition => _plane.position;

        private float Speed => _configuration.Yellow.Speed;
        private float FlightSeconds => _route == null ? 0f : _pass.GoneAt > 0f ? _pass.Pace.SecondsAt(_pass.GoneAt)
            : _route.IsEndless ? float.PositiveInfinity : _pass.Pace.SecondsAt(_route.Length);
        private float Seconds => (float)(_clock.Time - _pass.StartTime);
        private float Meters => _pass.Pace.MetersAt(Seconds);

        // How much of the round around the island it has flown.
        private float ShareOfRound => Mathf.Repeat((Meters - _route.CircleStart) / _route.CircleLength, 1f);

        [Inject]
        private void InjectDependencies(PlaneConfiguration configuration, DiveFarRockModel farRocks) {
            _configuration = configuration;
            _farRocks = farRocks;
        }

        private void Awake() {
            _clock = new SmoothServerClock(ClockMaxRateChange, ClockCatchUpPerSecond, ClockJumpGap);
            _colliders = _plane.GetComponentsInChildren<Collider>(true);
            _plane.gameObject.SetActive(false);
        }

        // Fast past the shop's platform, far off, and gone.
        [Server]
        public void ServerFlyIntro() {
            ServerStop();
            _planning = StartCoroutine(PlanIntro());
        }

        // Past the shop's platform to the island and around it. One already on its way starts over.
        [Server]
        public void ServerFlyPast() {
            ServerFlyIn(YellowPlaneStart.PastPlatform(transform.position, _configuration.Yellow, Random.value));
            _isPassingToIsland = true;
        }

        // Straight to the island and around it, for whoever is there.
        [Server]
        public void ServerFlyToIsland() =>
            ServerFlyIn(YellowPlaneStart.ToIsland(_island.position, transform.position, _configuration.Yellow, Random.value));

        // Its riders do not have to wait: fast to the island, slow again before it.
        [Server]
        public void ServerSpeedUp() {
            _isPassingToIsland = false;
            YellowPlaneSettings settings = _configuration.Yellow;
            YellowPlanePass pass = _pass;
            pass.Pace = pass.Pace.SpeedUp(Seconds + SpeedUpDelay, _route.CircleStart - settings.SlowAgainBefore, settings.FastSpeed, settings.Acceleration);
            _pass = pass;
        }

        // It dissolves and is gone.
        [Server]
        public void ServerVanish() {
            _isPassingToIsland = false;
            YellowPlanePass pass = _pass;
            pass.GoneAt = pass.Pace.MetersAt(Seconds + _configuration.Dissolve.VanishSeconds + SpeedUpDelay);
            _pass = pass;
        }

        // Off its circle to the shop's platform, where it is gone.
        [Server]
        public void ServerLeaveIsland() {
            if (IsCircling == false)
                return;

            YellowPlaneSettings settings = _configuration.Yellow;
            YellowPlaneEnd end = new(transform.position, settings.ArriveHeight, settings.GoneAfter);
            _planning = StartCoroutine(Plan(YellowPlaneStart.OffCircle(_circle, transform.position, ShareOfRound), end, LeaveCircle));
        }

        private void ServerFlyIn(IEnumerable<YellowPlaneStart> starts) {
            ServerStop();
            YellowPlaneEnd end = new(_island.position, _configuration.Yellow.CircleHeight, 0f);
            _planning = StartCoroutine(Plan(starts, end, FlyToCircle));
        }

        private void ServerStop() {
            _isPassingToIsland = false;
            if (_planning != null)
                StopCoroutine(_planning);
            // Not in its own way.
            if (_plane.gameObject.activeSelf)
                Show(false, 0f);

            Fly(default);
        }

        private IEnumerator PlanIntro() {
            YellowPlaneSettings settings = _configuration.Yellow;
            YellowPlaneObstacles obstacles = new(_farRocks, _solid, settings.WideRoom, _plane);
            Vector3[] points = null;
            foreach (Vector3[] best in YellowPlaneIntro.Search(transform.position, settings, obstacles.IsBlocked, Random.value)) {
                points = best;
                yield return null;
            }

            _planning = null;
            Fly(new YellowPlanePass { StartTime = NetworkTime.time, Points = points, Pace = YellowPlanePace.Steady(settings.IntroSpeed), IsIntro = true });
        }

        // Looks for the way over some frames; the plane goes on as before meanwhile.
        private IEnumerator Plan(IEnumerable<YellowPlaneStart> starts, YellowPlaneEnd end, Action<YellowPlaneWay> fly) {
            YellowPlaneObstacles obstacles = new(_farRocks, _solid, _configuration.Yellow.WideRoom, _plane);
            YellowPlaneWay way = default;
            foreach (YellowPlaneWay best in new YellowPlaneCourse(_configuration.Yellow, obstacles.IsBlocked).Search(starts, end)) {
                way = best;
                yield return null;
            }

            _planning = null;
            fly(way);
        }

        private void FlyToCircle(YellowPlaneWay way) {
            _circle = new YellowPlaneCircle(_island.position, way.EndPlace, way.EndHeading);
            Fly(new YellowPlanePass {
                StartTime = NetworkTime.time,
                Points = _circle.Join(way.Points),
                CirclePoints = YellowPlaneCircle.Points,
                Pace = YellowPlanePace.Steady(Speed)
            });
        }

        // The new pass begins with the round it flies now, so on every peer the plane goes on where it is.
        private void LeaveCircle(YellowPlaneWay way) {
            float share = ShareOfRound;
            float roundStart = Seconds - share * _route.CircleLength / Speed;
            Vector3[] points = _circle.Leave(way.Points, way.Start.CirclePoint, share);
            // Off the circle it speeds up.
            float metersOnCircle = (points.Length - way.Points.Length + 1) * _route.CircleLength / YellowPlaneCircle.Points;
            YellowPlaneSettings settings = _configuration.Yellow;
            Fly(new YellowPlanePass {
                StartTime = _pass.StartTime + roundStart,
                Points = points,
                Pace = YellowPlanePace.Steady(Speed).SpeedUp(metersOnCircle / Speed, new YellowPlaneRoute(points).Length - settings.SlowAgainBefore,
                    settings.FastSpeed, settings.Acceleration),
                SecondsBefore = _pass.SecondsBefore + roundStart
            });
        }

        private void Fly(YellowPlanePass pass) {
            _pass = pass;
            _route = RouteOf(pass);
        }

        private static YellowPlaneRoute RouteOf(YellowPlanePass pass) =>
            pass.IsOn ? new YellowPlaneRoute(pass.Points, pass.CirclePoints) : null;

        private void OnPassChanged(YellowPlanePass _, YellowPlanePass pass) =>
            _route = RouteOf(pass);

        // Only the rope holds a body on it: whoever lets go or jumps off is left behind.
        public bool Holds(Vector3 worldPoint) =>
            false;

        private void Update() {
            if (_clock.IsStarted)
                _clock.Compare(NetworkTime.time, _clock.Time + (Time.timeAsDouble - Time.fixedTimeAsDouble));
            else if (NetworkClient.active || NetworkServer.active)
                _clock.Start(NetworkTime.time);

            if (_plane.gameObject.activeSelf)
                StepDissolve(FlightSeconds - Seconds);
        }

        private void FixedUpdate() {
            Vector3 lastMove = PoseNow.position - PoseBefore.position;
            PoseBefore = PoseNow;
            if (_clock.IsStarted == false)
                return;

            _clock.Step(Time.fixedDeltaTime);
            float seconds = Seconds;
            bool isFlying = seconds >= 0f && seconds < FlightSeconds;
            if (isFlying)
                PoseNow = _route.PoseAt(Meters, _configuration.Yellow, seconds + _pass.SecondsBefore);
            else if (_route != null && seconds >= FlightSeconds && seconds < FlightSeconds + LeavingSeconds)
                PoseNow = new Pose(PoseNow.position + lastMove, PoseNow.rotation);

            if (isFlying != _plane.gameObject.activeSelf)
                Show(isFlying, seconds);
            if (isFlying == false)
                return;

            _body.MovePosition(PoseNow.position);
            _body.MoveRotation(PoseNow.rotation);
        }

        // The ropes hold it while it flies and let go as it is gone.
        private void Show(bool isFlying, float seconds) {
            if (isFlying) {
                // From elsewhere: it does not sweep over from there.
                PoseBefore = PoseNow;
                _plane.SetPositionAndRotation(PoseNow.position, PoseNow.rotation);
            }

            foreach (Collider part in _colliders)
                part.enabled = _pass.IsIntro == false;
            _ropeHandle.Give(isFlying ? netIdentity : null);
            _plane.gameObject.SetActive(isFlying);
            _dissolve?.WearUsual();
            _dissolve = null;
            IsVanishing = false;
            if (isFlying && seconds < _configuration.Dissolve.AppearSeconds)
                _dissolve = new PlaneDissolve(_plane, _configuration.Dissolve, true, seconds);
        }

        private void StepDissolve(float secondsLeft) {
            if (IsVanishing == false && secondsLeft <= _configuration.Dissolve.VanishSeconds) {
                _dissolve?.WearUsual();
                _dissolve = new PlaneDissolve(_plane, _configuration.Dissolve, false);
                IsVanishing = true;
            }

            _dissolve?.Step(Time.deltaTime);
        }
    }
}
