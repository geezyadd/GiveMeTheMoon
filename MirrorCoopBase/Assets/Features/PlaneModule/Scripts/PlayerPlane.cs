using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Models;
using Features.FloatingControllerModule;
using Features.GrabModule.Scripts;
using Features.GrappleModule;
using Features.PlayerBodyModule;
using Features.PlayerLifeModule.Scripts;
using Features.PlayerReplicaModule;
using Features.WeaponModule.Scripts.Network;
using Features.WeaponModule.Scripts.Parts.Delivery;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlaneModule {
    // A player's plane on the network. The owner calls it, the server lets them and syncs the ride, and every peer plays it
    // by itself: its own plane comes for the player, takes them in and lets them jump out. In flight the owner flies it and
    // sends its pose; the others show it from those. A death, a faint or a move of the player by the server (a respawn, a
    // map change) ends the ride at once.
    public sealed class PlayerPlane : NetworkBehaviour {
        // A call the server did not answer by then was refused.
        private const float CallTimeoutSeconds = 1.5f;
        private const float LateFrameSeconds = 0.1f;

        [SerializeField] private CharacterMovableBase _movable;
        [SerializeField] private FloatingController _floating;
        [SerializeField] private PlayerRagdollBody _ragdollBody;
        [SerializeField] private PlayerLifeBody _life;
        [SerializeField] private BodyStateChannel _bodyChannel;
        [SerializeField] private WeaponHolderSync _weaponSync;

        [SyncVar] private PlaneRide _ride;

        private PlaneConfiguration _configuration;
        private GrappleConfiguration _ropeLook;
        private LocalPlaneView _view;
        private PlaneControlLock _lock;
        private IShotDeliveryContext _shotDelivery;
        private PlaneCrosshairAim _crosshair;
        private IHeldItemRelease _heldItemRelease;
        private PlayerGrapple _grapple;
        private RagdollEyeSteadier _eye;
        // The ride's time when it began on this peer: the body slows down from then on, not from the call.
        private float _begunAt;
        private PlaneSeat _seat;
        private ShownBodyMotion _shownBody;
        private PlanePilot _pilot;
        private PlaneBodyReturn _return;
        private PlaneVehicle _vehicle;
        private PlaneApproach _approach;
        private PlaneCopyMotion _copy;
        private PlanePhase _phase;
        private int _endedRide = -1;
        private float _calledUntil;
        private float _nextPoseTime;
        private float _rollSide;

        // On this peer the player flies a plane now; not while they get in or jump out.
        public bool IsInPlane => _phase == PlanePhase.Flying;
        // The plane's weapons on this peer; null while there is no plane to fly.
        public PlaneArms Arms => IsInPlane && _vehicle != null ? _vehicle.Arms : null;

        private bool IsAble => _life.LifeState == PlayerLifeState.Alive && _life.IsFainted == false;
        private float RideSeconds => Mathf.Max(0f, (float)(NetworkTime.time - _ride.StartTime));

        [Inject]
        private void InjectDependencies(PlaneConfiguration configuration, GrappleConfiguration ropeLook, IGameCameraService cameras,
            PlayerActionLockModel actionLock, PlayerControlBlockModel controlBlock, CameraLookLockModel lookLock,
            IShotDeliveryContext shotDelivery) {
            _shotDelivery = shotDelivery;
            _configuration = configuration;
            _ropeLook = ropeLook;
            _view = new LocalPlaneView(cameras, actionLock);
            _lock = new PlaneControlLock(controlBlock, actionLock, lookLock);
        }

        private void Awake() {
            _heldItemRelease = GetComponent<IHeldItemRelease>();
            _grapple = GetComponent<PlayerGrapple>();
            _eye = GetComponentInChildren<RagdollEyeSteadier>(true);
            _seat = new PlaneSeat(_movable, _ragdollBody, _floating);
            _shownBody = new ShownBodyMotion(_ragdollBody.Model);
            _bodyChannel.OnPlaced += OnPlacedByServer;
            _bodyChannel.OnShifted += OnShifted;
        }

        private void OnDestroy() {
            _bodyChannel.OnPlaced -= OnPlacedByServer;
            _bodyChannel.OnShifted -= OnShifted;
            _lock?.Set(false);
            _pilot?.Discard();
            _return?.End();
            if (_vehicle != null)
                Destroy(_vehicle.gameObject);
        }

        public override void OnStopClient() {
            if (_phase != PlanePhase.None)
                Stop(true);

            FinishReturn();
            _lock?.Set(false);
        }

        // The owner: the plane comes from behind along this direction. The controls are off from this moment.
        public void OwnerCall(Vector3 direction) {
            Vector3 velocity = _movable.DrivenBody.Velocity;
            PlaneRide call = new() {
                Position = transform.position, Rotation = Quaternion.LookRotation(direction), IsStanding = _movable.IsSupported,
                Velocity = _movable.IsSupported ? Vector3.ProjectOnPlane(velocity, Vector3.up) : velocity
            };
            call = PlanePassage.Choose(call, _configuration.AimLayers, _configuration.Boarding, _configuration.Flight.Speed);
            _calledUntil = Time.time + CallTimeoutSeconds;
            _lock.Set(true);
            CmdBoard(call);
        }

        // The barrel roll the pilot holds: -1 left, 1 right, 0 none.
        public void OwnerRoll(float side) =>
            _rollSide = side;

        public void OwnerLeave() =>
            CmdLeave();

        [Command]
        private void CmdBoard(PlaneRide call) {
            if (_ride.IsOn || _phase != PlanePhase.None || IsAble == false || _movable.IsHeld)
                return;

            _heldItemRelease.ServerPutAway();
            call.Number = unchecked((byte)(_ride.Number + 1));
            call.IsOn = true;
            call.HasJumpedOut = false;
            call.StartTime = NetworkTime.time;
            _ride = call;
        }

        [Command]
        private void CmdLeave() =>
            ServerEnd(true);

        [Server]
        private void ServerEnd(bool hasJumpedOut) {
            if (_ride.IsOn == false)
                return;

            PlaneRide ended = _ride;
            ended.IsOn = false;
            ended.HasJumpedOut = hasJumpedOut;
            _ride = ended;
            if (IsAble)
                _heldItemRelease.ServerTakeOut();
        }

        private void Update() {
            if (_configuration == null || netIdentity == null || isClient == false && isServer == false)
                return;

            if (isServer && _ride.IsOn && IsAble == false)
                ServerEnd(false);

            if (_phase == PlanePhase.None)
                _shownBody.Sample(Time.time);

            bool isWanted = _ride.IsOn && _endedRide != _ride.Number;
            if (_phase == PlanePhase.None && isWanted)
                Begin();
            else if (_phase == PlanePhase.Boarding || _phase == PlanePhase.Flying)
                StopIfOver(isWanted);
            else if (_phase == PlanePhase.JumpingOut && IsAble == false)
                Stop(false);

            if (_phase == PlanePhase.Boarding)
                FlyIn();
            if (_phase == PlanePhase.Flying)
                ShowFlight();
            if (isOwned)
                _lock.Set(_phase == PlanePhase.Boarding || _phase == PlanePhase.JumpingOut
                          || _phase == PlanePhase.None && Time.time < _calledUntil);
        }

        private void FixedUpdate() {
            if (IsInPlane == false || isOwned == false || _vehicle == null)
                return;

            _vehicle.Fly(_view.Rotation, _rollSide, Time.fixedDeltaTime);
            SendPose();
        }

        private void LateUpdate() {
            if (_phase == PlanePhase.JumpingOut) {
                if (_pilot.StepJump(Time.deltaTime))
                    EndRide(_pilot.Velocity);
                return;
            }

            if (_return != null && _return.Step())
                _return = null;

            if (_phase == PlanePhase.None || _vehicle == null)
                return;

            _vehicle.LevelView();
            if (_phase == PlanePhase.Boarding)
                _pilot.StepBoarding(RideSeconds, _ride.IsStanding, _approach.Drift(RideSeconds - _begunAt), _vehicle);
            else
                _pilot.StepFlying(_vehicle);
        }

        private void Begin() {
            FinishReturn();
            _phase = PlanePhase.Boarding;
            _calledUntil = 0f;
            _approach = new PlaneApproach(_ride, _configuration.Boarding, _configuration.Flight.Speed);
            _begunAt = RideSeconds;
            Pose pose = _approach.PoseAt(_begunAt);
            _vehicle = Instantiate(_configuration.VehiclePrefab, pose.position, pose.rotation);
            _vehicle.BeginApproach();
            _pilot = new PlanePilot(_configuration.PilotPrefab, _configuration.Boarding, _ropeLook, _seat, _ragdollBody, _shownBody, transform,
                _eye.Shift, _ride.IsStanding, _configuration.AimLayers);
        }

        private void FlyIn() {
            float seconds = RideSeconds;
            bool isIn = seconds >= _configuration.Boarding.Seconds;
            // The way in goes on straight past its end, so a late frame does not hold the plane back; a much too late one does.
            float shown = Mathf.Min(seconds, _configuration.Boarding.Seconds + LateFrameSeconds);
            Pose pose = _approach.PoseAt(shown);
            _vehicle.Place(pose, _approach.Velocity(shown));
            if (isOwned && _view.IsOn == false && seconds >= _configuration.Boarding.ViewFrom)
                _view.Begin(_vehicle, _configuration);
            if (isIn)
                TakeOff(pose, shown);
        }

        private void TakeOff(Pose pose, float shown) {
            _phase = PlanePhase.Flying;
            _vehicle.RopeHandle.Give(netIdentity);
            _grapple.Handle = _vehicle.RopeHandle;
            _weaponSync.Equip(_vehicle.Arms, _vehicle.Arms);
            if (isOwned) {
                _vehicle.BeginFlight(_configuration.Flight);
                _crosshair = new PlaneCrosshairAim(_shotDelivery.CreateRaycast(_configuration.AimLayers), netId,
                    _configuration.AimRange, _configuration.AimStartAhead);
                return;
            }

            _copy = new PlaneCopyMotion(_configuration.CopyCatchUpPerSecond, _configuration.CopySnapDistance);
            // Until the pilot's first pose it flies on by itself.
            _copy.Receive(new PlanePose {
                Time = _ride.StartTime + shown, Position = pose.position, Rotation = pose.rotation,
                Velocity = _approach.Velocity(shown)
            });
            _vehicle.BeginCopy();
        }

        private void ShowFlight() {
            if (isOwned) {
                _vehicle.Arms.AimAt(_crosshair.GetPoint(_view.Eye, _vehicle.transform.position));
                _view.Lean(_rollSide, _vehicle.Bank);
                return;
            }

            _vehicle.Place(_copy.Step(new Pose(_vehicle.transform.position, _vehicle.transform.rotation),
                NetworkTime.time, Time.deltaTime), _copy.Velocity);
        }

        private void StopIfOver(bool isWanted) {
            if (_vehicle != null && isWanted)
                return;

            if (_vehicle != null && _phase == PlanePhase.Flying && _ride.HasJumpedOut && IsAble)
                JumpOut();
            else
                Stop(true);
        }

        private void JumpOut() {
            Vector3 velocity = isOwned ? _vehicle.Velocity : _copy.Velocity;
            // The pilot jumps facing where they look; on the other peers that is about where the plane flies.
            float yaw = (isOwned ? _view.Rotation : _vehicle.transform.rotation).eulerAngles.y;
            _pilot.BeginJump(_vehicle, velocity, _configuration.ExitSpeedShare, yaw);
            PlaneVehicle empty = _vehicle;
            LeavePlane();
            empty.FlyAway(velocity, _configuration.Boarding.FlyAwaySeconds);
            _phase = PlanePhase.JumpingOut;
        }

        // The ride is over at once, with no jump.
        private void Stop(bool keepsSpeed) {
            Vector3 velocity = keepsSpeed && isOwned && IsInPlane && _vehicle != null
                ? _vehicle.Velocity * _configuration.ExitSpeedShare
                : Vector3.zero;
            PlaneVehicle vehicle = _vehicle;
            LeavePlane();
            if (vehicle != null)
                Destroy(vehicle.gameObject);

            EndRide(velocity);
        }

        private void LeavePlane() {
            _endedRide = _ride.Number;
            _grapple.Handle = null;
            if (isOwned && _view.IsOn)
                _view.End();

            if (_vehicle != null && IsInPlane)
                _weaponSync.Unequip(_vehicle.Arms);

            _vehicle = null;
        }

        private void EndRide(Vector3 velocity) {
            _phase = PlanePhase.None;
            _return = _pilot.End(velocity, IsAble);
            _pilot = null;
            if (_return != null)
                _eye.GlideOn(velocity, PlaneBodyReturn.Seconds);
            if (isOwned)
                _lock.Set(false);
        }

        private void FinishReturn() {
            _return?.End();
            _return = null;
        }

        private void SendPose() {
            if (Time.time < _nextPoseTime)
                return;

            _nextPoseTime = Time.time + _configuration.PoseInterval;
            CmdSendPose(new PlanePose {
                Time = NetworkTime.time, Position = _vehicle.BodyPosition, Rotation = _vehicle.BodyRotation, Velocity = _vehicle.Velocity
            });
        }

        [Command(channel = Channels.Unreliable)]
        private void CmdSendPose(PlanePose pose) {
            ReceivePose(pose);
            RpcReceivePose(pose);
        }

        [ClientRpc(channel = Channels.Unreliable, includeOwner = false)]
        private void RpcReceivePose(PlanePose pose) {
            if (isServer == false)
                ReceivePose(pose);
        }

        private void ReceivePose(PlanePose pose) {
            if (IsInPlane && isOwned == false)
                _copy.Receive(pose);
        }

        // The player is somewhere else now. The place is newer than the ride, so the plane goes without moving the body.
        private void OnPlacedByServer(byte _) {
            if (_phase != PlanePhase.None)
                Stop(false);

            FinishReturn();
            _eye.StopGlide();
            if (isServer)
                ServerEnd(false);
        }

        private void OnShifted(Vector3 delta) {
            _return?.Shift(delta);
            _eye.ShiftGlide(delta);
            if (_phase == PlanePhase.None)
                return;

            _pilot.Shift(delta);
            _approach.Shift(delta);
            _copy?.Shift(delta);
            if (_vehicle != null)
                _vehicle.Shift(delta);
        }
    }
}
