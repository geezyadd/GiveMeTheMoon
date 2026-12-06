using Features.CharacterMovableModule.Scripts.Models;
using Features.FloatingControllerModule;
using Features.GameCoreModule.Contracts;
using Features.GrabModule.Scripts;
using Features.ShipModule.Scripts.Generated;
using Features.ShipModule.Scripts.Hull;
using Features.ShipModule.Scripts.Riding;
using Features.ShipModule.Scripts.Throttle;
using Game.Connection;
using Mirror;
using UnityEngine;
using UnityEngine.Assertions;
using Zenject;

namespace Features.ShipModule.Scripts {
    public sealed class ShipBase : MonoBehaviour {
        [SerializeField] private ShipSocket[] _sockets;
        [SerializeField] private ShipThrottleLever _throttle;
        [SerializeField] private Transform _destination;
        [SerializeField] private Rigidbody _body;
        [SerializeField] private BoxCollider _rideVolume;
        [SerializeField] private BoxCollider _deck;
        [SerializeField] private BoxCollider[] _deckColliders;
        [SerializeField] private ShipPoseSync _poseSync;
        [SerializeField] private ShipStatEntity _stats;
        [SerializeField] private ShipSocketsSync _socketStates;
        [SerializeField] private ShipStatsSync _statsSync;
        [SerializeField] private ShipHullVolume _hullVolume;
        [SerializeField] private ShipConditionSync _conditionSync;

        private ShipFlightSettings _flightSettings;
        private ShipAccumulativeStatsConfiguration _statsConfiguration;

        private ShipDeckCargo _cargo;
        private ShipDeckGeometry _deckGeometry;
        private ShipModules _modules;
        private ShipHullStat _hull;
        private ShipRiders _riders;
        private ShipCarrier _carrier;
        private ShipSeats _seats;
        private ShipSteering _steering;
        private ShipFlightControl _flightControl;
        private int _fixedSteps;
        private Pose _movedPose;
        private bool _hasMovedPose;
        private bool _flying;

        private IReadOnlyShipRunModel _run;
        private IShipRunService _runService;
        private CharacterMovableModel _characterMovableModel;
        private ShipRiderKeyModel _shipRiderKeyModel;
        private IReadOnlyShipThrottleModel _shipThrottleModel;
        private ConnectionNetworkEvents _connectionNetworkEvents;
        private HeldItemRegistry _heldItemRegistry;

        public Transform Destination => _destination;
        public bool IsFlying => _flying;
        internal BoxCollider RideVolume => _rideVolume;
        internal NetworkIdentity NetIdentity => _poseSync.netIdentity;
        public ShipSocket[] Sockets => _sockets;
        internal ShipSocketsSync SocketStates => _socketStates;
        public IShipDeckGeometry DeckGeometry => _deckGeometry;
        internal IShipModules Modules => _modules;
        internal IShipHullStat Hull => _hull;
        public IShipRiders Riders => _riders;
        // The ship as the carrier of the bodies on its deck.
        internal ICarrier Carrier => _carrier;
        internal IShipSeats Seats => _seats;
        internal IShipFlightControl FlightControl => _flightControl;
        internal IShipDeckCargo Cargo => _cargo;
        internal ShipPoseSync PoseSync => _poseSync;
        public ShipHullVolume HullVolume => _hullVolume;
        internal ShipConditionSync ConditionSync => _conditionSync;
        public IShipKnockback Knockback => _flightControl;
        public IShipHold Hold => _flightControl;
        // The ship's own cruise travel, m/s: its cruise speed along the heading (zero when it stands, before the flight
        // and in landing; knockbacks, dodge and wobble left out).
        // The installed helm's turn rate share (1 = full; no helm counts as 1).
        public float TurnRateMultiplier => _modules != null ? _modules.GetTurnRateMultiplier() : 1f;

        public Vector3 CruiseVelocity => _flightControl != null ? _flightControl.CruiseVelocity : Vector3.zero;

        // Server: the throttle lever back to 0 (the ship stops and holds still until someone moves it).
        public void ServerCutThrottle() =>
            _throttle?.ServerMove(0f);
        internal ShipThrottleLever Throttle => _throttle;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        // Public for the loop tests: their pilot faces the ship to the destination, as a crew does by radar.
        public IShipFlightControlDebug FlightControlDebug => _flightControl;
#endif

        public bool CanLaunch =>
            LaunchReadiness == ShipLaunchReadiness.Ready;

        public ShipLaunchReadiness LaunchReadiness {
            get {
                if (_flying || _run.Phase != ShipRunPhase.Build)
                    return ShipLaunchReadiness.NotAtStation;

                if (_run.LaunchLocked)
                    return ShipLaunchReadiness.RouteEnded;

                return HasRequiredModules() ? ShipLaunchReadiness.Ready : ShipLaunchReadiness.MissingRequiredModule;
            }
        }

        [Inject]
        private void InjectDependencies(
            ShipFlightSettings settings,
            ShipAccumulativeStatsConfiguration statsConfiguration,
            IReadOnlyShipRunModel run,
            IShipRunService runService,
            CharacterMovableModel characterMovableModel,
            ShipRiderKeyModel shipRiderKeyModel,
            IReadOnlyShipThrottleModel shipThrottleModel,
            ConnectionNetworkEvents connectionNetworkEvents,
            HeldItemRegistry heldItemRegistry) {
            _flightSettings = settings;
            _statsConfiguration = statsConfiguration;

            _run = run;
            _runService = runService;
            _characterMovableModel = characterMovableModel;
            _shipRiderKeyModel = shipRiderKeyModel;
            _shipThrottleModel = shipThrottleModel;
            _connectionNetworkEvents = connectionNetworkEvents;
            _heldItemRegistry = heldItemRegistry;
        }

        private void Awake() {
            Assert.IsTrue(
                _sockets != null && _stats != null && _socketStates != null && _statsSync != null && _hullVolume != null
                && _conditionSync != null && _throttle != null,
                name + " needs its sockets, socket states, stat entity, stats sync, hull volume, condition sync and throttle wired.");
            _deckGeometry = new ShipDeckGeometry(transform, _deck, _deckColliders);
            ShipStatSheet statSheet = new ShipStatSheet(_stats);
            _modules = new ShipModules(_sockets, statSheet, _statsSync, _conditionSync, ReadStatsConfiguration);
            _hull = new ShipHullStat(statSheet, _modules);
            _carrier = GetComponent<ShipCarrier>();
            _riders = new ShipRiders(this, ReadCharacterMovables, ReadRiderKeys);
            _seats = new ShipSeats(this, _sockets, _riders);
            _steering = new ShipSteering(_sockets);
            _flightControl = new ShipFlightControl(ReadFlightSettings, _modules, _steering, ReadThrottle);
            _cargo = new ShipDeckCargo(transform, this, _poseSync, ReadFlightSettings);
            if (_poseSync != null)
                _poseSync.BindShip(this, transform);

            _modules.ApplyDefaultStats();
        }

        private void Start() {
            _connectionNetworkEvents.MapUnloading += OnMapUnloading;
            _heldItemRegistry.OnItemReleased += _cargo.OnItemReleased;
        }

        private void OnDestroy() {
            _connectionNetworkEvents.MapUnloading -= OnMapUnloading;
            _heldItemRegistry.OnItemReleased -= _cargo.OnItemReleased;
            _riders.ReleaseAllOnLeave();
        }

        // Every peer leaves the map before the players are teleported to the next one: a rider still bound here would
        // be carried back onto this ship and be left in the void when the ship goes with the map.
        private void OnMapUnloading(string sceneName) {
            _riders.ReleaseAllOnLeave();
            if (NetworkServer.active == false)
                return;

            _seats.ClearAllOccupants();
            _throttle.ServerReset();
        }

        internal bool ServerRequestLaunch() {
            return NetworkServer.active && _runService != null && _runService.ServerTryLaunch(this);
        }

        internal void BeginTakeoff(
            Vector3 from,
            Vector3 hover,
            Quaternion heading,
            float takeoffSeconds,
            float dodgeRangeScale,
            ShipFlightMode mode) {
            if (NetworkServer.active == false || _flying)
                return;

            _flightControl.BeginTakeoff(
                from,
                hover,
                heading,
                takeoffSeconds,
                dodgeRangeScale,
                mode);
            SleepBody();
            if (_body != null)
                _body.interpolation = RigidbodyInterpolation.Interpolate;
            _flying = true;
            if (_poseSync != null)
                _poseSync.ServerSetFlying(true);

            _cargo.ServerBoardDeckItems();
        }

        internal void BeginCruise() {
            if (NetworkServer.active == false || _flying == false)
                return;

            _flightControl.BeginCruise();
        }

        internal void BeginLanding(Vector3 padPoint, float landingSeconds, Vector3 faceDirection) {
            if (NetworkServer.active == false || _flying == false)
                return;

            _flightControl.BeginLanding(padPoint, landingSeconds, faceDirection, transform.rotation);
        }

        internal void ServerFinishFlight() {
            if (NetworkServer.active == false)
                return;

            _flightControl.Stop();
            _flying = false;
            if (_poseSync != null)
                _poseSync.ServerSetFlying(false);

            WakeBody();
            _riders.ServerReleaseRiders();
        }

        internal void ServerResetForBuild(Vector3 berth, Quaternion rotation) {
            if (NetworkServer.active == false)
                return;

            if (_flying) {
                _flightControl.Stop();
                _flying = false;
                if (_poseSync != null)
                    _poseSync.ServerSetFlying(false);
            }

            // Seated riders stay bound at a station too: release them on every reset, or one seated at the helm keeps
            // hanging at the seat after the ship and its seats are reset.
            _riders.ServerReleaseRiders();
            _seats.ClearAllOccupants();
            _modules.ResetInstalledModules();
            _conditionSync.ServerClearOpenBreaches();
            // A run starts with this reset: full hull for the new max, and a ship with no stat modules publishes
            // nothing on uninstall, so the repair's publish covers that too.
            _hull.ServerRepair();
            _flightControl.UnlockControls();
            _throttle.ServerReset();

            ApplyDisplayPose(berth, rotation);
            SleepBody();
            if (_poseSync != null)
                _poseSync.ServerSnap(berth, rotation);
        }

        internal void ServerSettleAfterLanding() {
            if (NetworkServer.active == false)
                return;

            _flightControl.Stop();
            _flightControl.UnlockControls();
            _riders.FollowRiders(0f);
            _flying = false;
            if (_poseSync != null)
                _poseSync.ServerSetFlying(false);

            _seats.ServerUnseatRiders();
            _throttle.ServerReset();

            SleepBody();
            if (_poseSync != null)
                _poseSync.ServerSnap(transform.position, transform.rotation);
        }

        internal void OnClientFlightChanged(bool flying) {
            if (NetworkServer.active)
                return;

            // Riders are released by the server (ShipRider.ServerRelease) after the landing snap and origin shift.
            _flying = flying;
            // A client's ship is moved on physics steps in flight (ClientFlightStep) and drawn between them.
            if (_body != null)
                _body.interpolation = flying ? RigidbodyInterpolation.Interpolate : RigidbodyInterpolation.None;
        }

        internal void ServerApplyWorldShift(Vector3 delta) {
            _flightControl.ShiftWorld(delta);
            Vector3 position = transform.position + delta;
            ApplyDisplayPose(position, transform.rotation);
            if (_poseSync == null)
                return;

            _poseSync.ServerRecordWorldShift(delta);

            // A snap ends the flight on clients (it doubles as the landing berth snap), so a shift in flight is sent
            // as a shift of the client's interpolation buffer instead.
            if (_flying)
                _poseSync.ServerShift(delta, position, transform.rotation);
            else
                _poseSync.ServerSnap(position, transform.rotation);
        }

        internal void ServerRemoveRider(ShipRider rider) {
            if (NetworkServer.active == false)
                return;

            _seats.ClearOccupant(rider);
            _riders.Remove(rider);
        }

        private void FixedUpdate() {
            _fixedSteps += 1;
        }

        // The server's flight, once per physics step (ShipCarrier runs it before anything that rides): the ship's body
        // goes to the flight's pose by MovePosition / MoveRotation and is interpolated between steps, so the ship and all
        // that follows its drawn pose move smoothly.
        internal void ServerFlightStep(float dt) {
            if (_flying == false || NetworkServer.active == false)
                return;

            _flightControl.ServerStep(dt);
            if (_flightControl.IsActive == false)
                return;

            MoveBody(_flightControl.Position, _flightControl.Rotation);
        }

        // A client's flight, once per physics step (ShipCarrier runs it): the pose from the pose sync's buffer at this
        // step's time, moved onto the body like the server's, so the ship moves on physics steps on every peer.
        internal void ClientFlightStep(float dt) {
            if (_flying == false || NetworkServer.active || _poseSync == null)
                return;

            _poseSync.ClientStep(dt, _steering.IsSteeredByLocalPlayer());
        }

        // Moves the ship's body to a pose in this physics step (interpolated while flying), or places it at once without
        // a body.
        internal void MoveBody(Vector3 position, Quaternion rotation) {
            _movedPose = new Pose(position, rotation);
            _hasMovedPose = true;
            if (_body == null) {
                ApplyDisplayPose(position, rotation);
                return;
            }

            _body.MovePosition(position);
            _body.MoveRotation(rotation);
        }

        // The ship's pose on this physics step, taken once per step after the flight step: the pose the flight moved the
        // body to (MovePosition only takes effect in the physics step, so the body still has the last step's pose), or,
        // when nothing moved it, where its body or transform is.
        internal Pose TakeStepPose() {
            if (_hasMovedPose) {
                _hasMovedPose = false;
                return _movedPose;
            }

            return _body != null ? new Pose(_body.position, _body.rotation) : new Pose(transform.position, transform.rotation);
        }

        internal int ConsumeFixedSteps() {
            int steps = _fixedSteps;
            _fixedSteps = 0;
            return steps;
        }

        private void LateUpdate() {
            // An item released this frame goes onto the deck where it left the hand (its place on the ship was taken then).
            if (NetworkServer.active)
                _cargo.ServerReleaseGrabbed();

            if (_flying && NetworkServer.active) {
                if (_poseSync != null)
                    _poseSync.ServerPublish(transform.position, transform.rotation, _flightControl.Velocity);

                if (_runService != null)
                    _runService.ServerTick();
            }

            _cargo.Follow(NetworkServer.active);
            _riders.FollowRiders(Time.deltaTime);
        }

        internal Vector3 ToShipLocal(Vector3 worldPosition) =>
            Quaternion.Inverse(transform.rotation) * (worldPosition - transform.position);

        internal void ApplyDisplayPose(Vector3 position, Quaternion rotation) {
            transform.SetPositionAndRotation(position, rotation);
            if (_body == null)
                return;

            _body.position = position;
            _body.rotation = rotation;
            _body.StopIfDynamic();
        }

        // The injected settings are read on use, so the parts do not depend on injection before Awake.
        private ShipFlightSettings ReadFlightSettings() =>
            _flightSettings;

        private ShipAccumulativeStatsConfiguration ReadStatsConfiguration() =>
            _statsConfiguration;

        private CharacterMovableModel ReadCharacterMovables() =>
            _characterMovableModel;

        private ShipRiderKeyModel ReadRiderKeys() =>
            _shipRiderKeyModel;

        private float ReadThrottle() =>
            _shipThrottleModel.Position;

        private bool HasRequiredModules() {
            bool anyRequired = false;
            for (int i = 0; i < _sockets.Length; i++) {
                ShipSocket socket = _sockets[i];
                if (socket == null || socket.RequiredForLaunch == false)
                    continue;

                anyRequired = true;
                if (socket.IsOccupied == false)
                    return false;
            }

            return anyRequired;
        }

        private void SleepBody() {
            if (_body == null)
                return;

            _body.isKinematic = true;
            _body.useGravity = false;
            _body.interpolation = RigidbodyInterpolation.None;
        }

        private void WakeBody() {
            if (_body == null)
                return;

            _body.interpolation = RigidbodyInterpolation.None;
        }
    }
}
