using System.Collections.Generic;
using Features.DioramaModule.Level;
using Mirror;
using UnityEngine;

namespace Features.DioramaModule.Claw {
    // The claw of the toy machine. The watching player drives it and lets it down; it takes the first thing it meets: a
    // toy, or a runner nothing lies on. The next press opens it. Nothing is left to chance: what is under it is held. The
    // server decides, every peer moves its own copy in the physics steps, before the riders (execution order).
    [DefaultExecutionOrder(-200)]
    public sealed class DioramaClaw : DioramaLevelPiece {
        private const float SEND_SECONDS = 0.05f;
        // Another watcher may take over once the one who drives has been still for that long.
        private const float DRIVER_SECONDS = 1f;
        private const float LOST_SECONDS = 0.6f;

        [SerializeField] private DioramaWater _level;
        [SerializeField] private DioramaClawToys _toys;
        [SerializeField] private DioramaClawGrip _grip;
        [SerializeField] private DioramaClawLook _look;
        [SerializeField] private DioramaClawMouth _mouth;
        [SerializeField] private DioramaClawRoof _roof;
        [SerializeField] private DioramaClawShow _show;
        [Tooltip("Not there = somebody has just won.")]
        [SerializeField] private GameObject _prize;
        [SerializeField] private DioramaClawArea _area = new();
        [SerializeField] private DioramaClawMotion _motion = new();
        [SerializeField, Min(0.5f)] private float _driveSpeed = 3f;
        [Tooltip("Of the grip, when it is up.")]
        [SerializeField] private float _carryHeight = 8.9f;
        [Tooltip("How far a toy's top goes into the claw.")]
        [SerializeField, Min(0f)] private float _toyDepth = 1.2f;
        [Tooltip("A runner's body this near to the claw's middle is taken. Less than the grip's half size: the owner sees it a moment later.")]
        [SerializeField, Min(0.1f)] private float _runnerReach = 0.8f;
        [Tooltip("Stands still below before it closes: the slower peers catch up.")]
        [SerializeField, Min(0f)] private float _settleSeconds = 0.35f;
        [SerializeField, Min(0f)] private float _gripSeconds = 0.4f;

        [SyncVar] private DioramaClawState _state;

        private readonly List<Vector3> _runners = new();
        private NetworkConnectionToClient _driver;
        private Vector2 _drive;
        private float _driveTime;
        private float _nextSendTime;
        private float _phaseSeconds;
        private float _lostSeconds;
        private bool _hadRunners;
        private Vector2 _spot;
        private Vector2 _home;
        private Vector3 _place;

        public DioramaClawState State => _state;

        private DioramaClawState Home => new() { Spot = _home, Height = _carryHeight, Load = DioramaClawState.EMPTY };

        private void Awake() {
            Vector3 place = _grip.transform.localPosition;
            _home = new Vector2(place.x, place.z);
            _state = Home;
            Place();
        }

        public override void OnStartServer() {
            _state = Home;
            _spot = _home;
        }

        // Who joins sees it where it is.
        public override void OnStartClient() =>
            Place();

        private void FixedUpdate() {
            if (isServer)
                ServerStep(Time.fixedDeltaTime);

            _place = _motion.Step(_place, _state.Spot, _state.Height, Time.fixedDeltaTime);
            _grip.Step(transform.TransformPoint(_place), transform.rotation, _state.HasRunner);
            _toys.Step(_state.Load, _state.HasToy ? GetHeldPlace() : Vector3.zero);
            _look.Step(_state, _place, _area, _motion.SideVelocity);
            _look.Hold(_state.HasToy ? _toys.GetLook(_state.Load) : null);
            _mouth.Step(_state.HasRunner, Time.fixedDeltaTime);
            _roof.Step(_level, _state.HasRunner);
            _show.Step(_state, _place, _motion.SideVelocity, _prize.activeSelf == false);
        }

        // On the peer who looks into the machine.
        public void Drive(Vector2 direction) =>
            CmdDrive(direction);

        public void Press() =>
            CmdPress();

        // Whoever is still inside begins again: a toy may lie where they are.
        [Server]
        public override void ServerReturnHome() {
            _toys.ServerReturnHome();
            _spot = _home;
            _state = Home;
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values)
                if (connection.identity != null && _level.IsInLevel(connection.identity))
                    _level.ServerReturn(connection.identity);
        }

        [Command(requiresAuthority = false)]
        private void CmdDrive(Vector2 direction, NetworkConnectionToClient sender = null) {
            if (ServerIsDriver(sender))
                _drive = Vector2.ClampMagnitude(direction, 1f);
        }

        [Command(requiresAuthority = false)]
        private void CmdPress(NetworkConnectionToClient sender = null) {
            if (ServerIsDriver(sender) == false || _state.Phase != DioramaClawPhase.Free)
                return;

            if (_state.Load == DioramaClawState.EMPTY)
                ServerLower();
            else
                ServerRelease();
        }

        private bool ServerIsDriver(NetworkConnectionToClient sender) {
            if (sender != _driver && Time.time < _driveTime + DRIVER_SECONDS)
                return false;

            _driver = sender;
            _driveTime = Time.time;
            return true;
        }

        private void ServerStep(float deltaTime) {
            ServerFindRunners();
            _phaseSeconds += deltaTime;
            // Its messages stopped: the watcher has left.
            if (Time.time >= _driveTime + DRIVER_SECONDS)
                _drive = Vector2.zero;

            switch (_state.Phase) {
                case DioramaClawPhase.Free:
                    ServerDrive(deltaTime);
                    break;
                case DioramaClawPhase.Lowering:
                    if (Mathf.Approximately(_place.y, _state.Height) == false)
                        _phaseSeconds = 0f;
                    else if (_phaseSeconds >= _settleSeconds)
                        ServerClose();
                    break;
                case DioramaClawPhase.Gripping:
                    if (_phaseSeconds >= _gripSeconds)
                        ServerChange(DioramaClawPhase.Raising, _carryHeight, _state.Load, true);
                    break;
                case DioramaClawPhase.Raising:
                    if (Mathf.Approximately(_place.y, _carryHeight))
                        ServerChange(DioramaClawPhase.Free, _carryHeight, _state.Load, _state.Load != DioramaClawState.EMPTY);
                    break;
            }

            ServerCheckRunner(deltaTime);
            _toys.ServerSettle(_state.Load, _runners);
        }

        private void ServerDrive(float deltaTime) {
            Vector2 wished = _spot + _drive * (_driveSpeed * deltaTime);
            Vector2 fitted = _state.HasToy ? _area.FitToy(wished) : _area.FitClaw(wished);
            _spot = Vector2.MoveTowards(_spot, fitted, _driveSpeed * deltaTime);
            if (_spot == _state.Spot || Time.time < _nextSendTime)
                return;

            _nextSendTime = Time.time + SEND_SECONDS;
            DioramaClawState state = _state;
            state.Spot = _spot;
            _state = state;
        }

        private void ServerLower() {
            if (_area.IsAtTower(_spot)) {
                RpcRefuse();
                return;
            }

            // A runner on the toy: they are met first, so it stops at their feet.
            bool hasToy = _toys.ServerFindTop(_spot, out _, out float top) && ServerFindRunner(top) == false;
            ServerChange(DioramaClawPhase.Lowering, hasToy ? top - _toyDepth : top, DioramaClawState.EMPTY, false, hasToy == false);
        }

        private void ServerClose() {
            int load = DioramaClawState.EMPTY;
            bool hasToy = _toys.ServerFindTop(_spot, out int toy, out float top);
            bool isAtFeet = Mathf.Abs(_state.Height - top) < 0.1f;
            if (isAtFeet && ServerFindRunner(top))
                load = DioramaClawState.RUNNER;
            else if (hasToy)
                load = toy;
            ServerChange(DioramaClawPhase.Gripping, _state.Height, load, true);
        }

        private void ServerRelease() {
            if (_state.HasToy && _toys.ServerTryRelease(_state.Load, GetHeldPlace(), _runners) == false) {
                RpcRefuse();
                return;
            }

            ServerChange(DioramaClawPhase.Free, _carryHeight, DioramaClawState.EMPTY, false);
        }

        private void ServerChange(DioramaClawPhase phase, float height, int load, bool isClosed, bool isNarrow = false) {
            _phaseSeconds = 0f;
            _lostSeconds = 0f;
            _state = new DioramaClawState { Phase = phase, Spot = _spot, Height = height, Load = load, IsClosed = isClosed, IsNarrow = isNarrow };
        }

        // A runner whose own peer had walked on by the time it closed is not in it.
        private void ServerCheckRunner(float deltaTime) {
            if (_state.HasRunner == false)
                return;

            bool isHeld = false;
            foreach (Vector3 runner in _runners)
                isHeld |= _grip.Holds(transform.TransformPoint(runner));
            _lostSeconds = isHeld ? 0f : _lostSeconds + deltaTime;
            if (_lostSeconds < LOST_SECONDS)
                return;

            _lostSeconds = 0f;
            DioramaClawState state = _state;
            state.Load = DioramaClawState.EMPTY;
            state.IsClosed = false;
            _state = state;
        }

        // Whether somebody stands at that height under the claw with nothing over them.
        private bool ServerFindRunner(float feet) {
            foreach (Vector3 runner in _runners)
                if (Vector2.Distance(new Vector2(runner.x, runner.z), _spot) <= _runnerReach
                    && runner.y >= feet - 0.3f && _toys.ServerIsCovered(runner) == false)
                    return true;

            return false;
        }

        // Once the last one has left, everything goes home for the next.
        private void ServerFindRunners() {
            _runners.Clear();
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values)
                if (connection.identity != null && _level.IsInLevel(connection.identity))
                    _runners.Add(transform.InverseTransformPoint(connection.identity.transform.position));

            bool hasRunners = _runners.Count > 0;
            if (_hadRunners && hasRunners == false)
                ServerReturnHome();
            _hadRunners = hasRunners;
        }

        private Vector3 GetHeldPlace() =>
            _place + Vector3.up * (_toyDepth - _toys.GetHeight(_state.Load));

        [ClientRpc]
        private void RpcRefuse() =>
            _look.Refuse();

        private void Place() {
            _place = new Vector3(_state.Spot.x, _state.Height, _state.Spot.y);
            _grip.Place(transform.TransformPoint(_place), transform.rotation);
        }
    }
}
