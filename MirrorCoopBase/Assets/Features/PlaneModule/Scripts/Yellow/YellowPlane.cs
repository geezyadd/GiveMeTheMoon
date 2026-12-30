using System.Collections;
using Features.DiveModule.FarRocks;
using Features.GameCoreModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlaneModule.Yellow {
    // The yellow plane nobody flies: fast and far off past the shop's platform, only to be seen and to leave its note
    // (YellowPlaneNote). It has no colliders, so no rope hooks it. This object stays on the platform, only the plane under it
    // moves; every peer moves its own by the time.
    public sealed class YellowPlane : NetworkBehaviour {
        // How its clock keeps to the server's (SmoothServerClock).
        private const float ClockMaxRateChange = 0.05f;
        private const float ClockCatchUpPerSecond = 1f;
        private const float ClockJumpGap = 0.5f;

        [Tooltip("The plane itself, off between its flights.")]
        [SerializeField] private Transform _plane;
        [Tooltip("The island its note tells of.")]
        [SerializeField] private Transform _island;
        [Tooltip("What it flies around.")]
        [SerializeField] private LayerMask _solid;

        [SyncVar] private YellowPlanePass _pass;

        private PlaneConfiguration _configuration;
        private DiveFarRockModel _farRocks;
        private SmoothServerClock _clock;
        private PlaneDissolve _dissolve;
        // Server only: it looks for its way.
        private Coroutine _planning;

        public bool IsInSight => _plane.gameObject.activeSelf;
        public bool IsFlying => _planning != null || IsInSight || IsOnItsWay(Seconds);
        public bool IsVanishing { get; private set; }
        public Vector3 IslandPosition => _island.position;
        public Vector3 DrawnPosition => _plane.position;

        private float Seconds => (float)(_clock.Time - _pass.StartTime);
        private float FlightSeconds => _pass.Length / _configuration.Yellow.Speed;

        [Inject]
        private void InjectDependencies(PlaneConfiguration configuration, DiveFarRockModel farRocks) {
            _configuration = configuration;
            _farRocks = farRocks;
        }

        private void Awake() {
            _clock = new SmoothServerClock(ClockMaxRateChange, ClockCatchUpPerSecond, ClockJumpGap);
            _plane.gameObject.SetActive(false);
        }

        // Past the shop's platform and gone. Not while it flies.
        [Server]
        public void ServerFlyPast() {
            if (IsFlying == false)
                _planning = StartCoroutine(Plan());
        }

        // Looks for the way over some frames.
        private IEnumerator Plan() {
            YellowPlaneSettings settings = _configuration.Yellow;
            YellowPlaneObstacles obstacles = new(_farRocks, _solid, settings.LeastRoom);
            Vector3[] points = null;
            foreach (Vector3[] best in YellowPlaneFlyBy.Search(transform.position, settings, obstacles.IsBlocked, Random.value)) {
                points = best;
                yield return null;
            }

            _planning = null;
            _pass = new YellowPlanePass { StartTime = NetworkTime.time, From = points[0], To = points[^1] };
        }

        private bool IsOnItsWay(float seconds) =>
            _pass.IsOn && seconds >= 0f && seconds < FlightSeconds;

        private void Update() {
            if (_clock.IsStarted) {
                _clock.Step(Time.deltaTime);
                _clock.Compare(NetworkTime.time, _clock.Time);
            } else if (NetworkClient.active || NetworkServer.active) {
                _clock.Start(NetworkTime.time);
            } else {
                return;
            }

            float seconds = Seconds;
            bool isFlying = IsOnItsWay(seconds);
            if (isFlying) {
                Pose pose = _pass.PoseAt(seconds, _configuration.Yellow);
                _plane.SetPositionAndRotation(pose.position, pose.rotation);
            }

            if (isFlying != IsInSight)
                Show(isFlying, seconds);
            if (isFlying)
                StepDissolve(FlightSeconds - seconds);
        }

        private void Show(bool isFlying, float seconds) {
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
