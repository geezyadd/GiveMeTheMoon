using System;
using System.Collections;
using System.Collections.Generic;
using Features.DebugModule.Contracts;
using Features.DiveModule.FarRocks;
using Features.FloatingControllerModule;
using Features.GameCoreModule.Contracts;
using Features.GrappleModule;
using Mirror;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace Features.PlaneModule.Yellow {
    // The yellow plane nobody flies: it passes the crew's platform, flies around the cartridge's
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
        private bool _isVanishing;
        // Server only.
        private Coroutine _planning;
        private YellowPlaneCircle _circle;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private IDebugActionRegistry _debugActions;
        private IDisposable _debugAction;

        [Inject]
        private void InjectDebugActions(IDebugActionRegistry debugActions) =>
            _debugActions = debugActions;
#endif

        public bool IsInSight => _plane.gameObject.activeSelf;
        public Vector3 IslandPosition => _island.position;
        public bool IsFlying => _planning != null || _plane.gameObject.activeSelf || (_pass.IsOn && Seconds < FlightSeconds);

        // It has got to its circle around the island and stays on it.
        public bool IsCircling => _planning == null && _route is { IsEndless: true } && Seconds * Speed >= _route.CircleStart;

        public uint CarrierId => netId;
        public Pose PoseBefore { get; private set; }
        public Pose PoseNow { get; private set; }
        public Quaternion DrawnRotation => _plane.rotation;
        public Vector3 DrawnPosition => _plane.position;

        private float Speed => _configuration.Yellow.Speed;
        private float FlightSeconds => _route == null ? 0f : _route.IsEndless ? float.PositiveInfinity : _route.Length / Speed;
        private float Seconds => (float)(_clock.Time - _pass.StartTime);

        // How much of the round around the island it has flown.
        private float ShareOfRound => Mathf.Repeat((Seconds * Speed - _route.CircleStart) / _route.CircleLength, 1f);

        [Inject]
        private void InjectDependencies(PlaneConfiguration configuration, DiveFarRockModel farRocks) {
            _configuration = configuration;
            _farRocks = farRocks;
        }

        private void Awake() {
            _clock = new SmoothServerClock(ClockMaxRateChange, ClockCatchUpPerSecond, ClockJumpGap);
            _plane.gameObject.SetActive(false);
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public override void OnStartServer() =>
            _debugAction = _debugActions.Register(new DebugActionDefinition(DebugSections.FLIGHT, "Yellow plane: fly past",
                "The yellow plane flies past the shop's platform, circles the cartridge's island until the cartridge is taken and flies back; hook it with the rope. Only the host.", () => null, ServerFlyPast));

        public override void OnStopServer() =>
            _debugAction?.Dispose();
#endif

        // Past the shop's platform to the island and around it. One already on its way starts over.
        [Server]
        public void ServerFlyPast() =>
            ServerFlyIn(YellowPlaneStart.PastPlatform(transform.position, _configuration.Yellow, Random.value));

        // Straight to the island and around it, for whoever is there.
        [Server]
        public void ServerFlyToIsland() =>
            ServerFlyIn(YellowPlaneStart.ToIsland(_island.position, transform.position, _configuration.Yellow, Random.value));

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
            if (_planning != null)
                StopCoroutine(_planning);
            // Not in its own way.
            if (_plane.gameObject.activeSelf)
                Show(false, 0f);

            Fly(default);
            YellowPlaneEnd end = new(_island.position, _configuration.Yellow.CircleHeight, 0f);
            _planning = StartCoroutine(Plan(starts, end, FlyToCircle));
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
            Fly(new YellowPlanePass { StartTime = NetworkTime.time, Points = _circle.Join(way.Points), CirclePoints = YellowPlaneCircle.Points });
        }

        // The new pass begins with the round it flies now, so on every peer the plane goes on where it is.
        private void LeaveCircle(YellowPlaneWay way) {
            float share = ShareOfRound;
            float roundStart = Seconds * Speed - share * _route.CircleLength;
            Fly(new YellowPlanePass {
                StartTime = _pass.StartTime + roundStart / (double)Speed,
                Points = _circle.Leave(way.Points, way.Start.CirclePoint, share),
                FlownBefore = _pass.FlownBefore + roundStart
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
                PoseNow = _route.PoseAt(seconds * Speed, _configuration.Yellow, _pass.FlownBefore);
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

            _ropeHandle.Give(isFlying ? netIdentity : null);
            _plane.gameObject.SetActive(isFlying);
            _dissolve?.WearUsual();
            _dissolve = null;
            _isVanishing = false;
            if (isFlying && seconds < _configuration.Dissolve.AppearSeconds)
                _dissolve = new PlaneDissolve(_plane, _configuration.Dissolve, true, seconds);
        }

        private void StepDissolve(float secondsLeft) {
            if (_isVanishing == false && secondsLeft <= _configuration.Dissolve.VanishSeconds) {
                _dissolve?.WearUsual();
                _dissolve = new PlaneDissolve(_plane, _configuration.Dissolve, false);
                _isVanishing = true;
            }

            _dissolve?.Step(Time.deltaTime);
        }
    }
}
