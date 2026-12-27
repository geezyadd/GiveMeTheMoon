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
    // A player's plane on the network. The owner asks for it, the server lets them in and syncs the ride, every peer puts
    // its own plane there with the player in it. The owner flies it and sends its pose; the others show it from those. A
    // death, a faint or a move of the player by the server (a respawn, a map change) ends the ride.
    public sealed class PlayerPlane : NetworkBehaviour {
        [SerializeField] private CharacterMovableBase _movable;
        [SerializeField] private FloatingController _floating;
        [SerializeField] private PlayerRagdollBody _ragdollBody;
        [SerializeField] private PlayerLifeBody _life;
        [SerializeField] private BodyStateChannel _bodyChannel;
        [SerializeField] private WeaponHolderSync _weaponSync;

        [SyncVar] private PlaneRide _ride;

        private PlaneConfiguration _configuration;
        private LocalPlaneView _view;
        private IShotDeliveryContext _shotDelivery;
        private PlaneCrosshairAim _crosshair;
        private IHeldItemRelease _heldItemRelease;
        private PlayerGrapple _grapple;
        private PlaneSeat _seat;
        private PlaneVehicle _vehicle;
        private PlaneCopyMotion _copy;
        private bool _isInPlane;
        private int _endedRide = -1;
        private float _nextPoseTime;
        private float _rollSide;

        // On this peer the player sits in a plane now.
        public bool IsInPlane => _isInPlane;
        // The plane's weapons on this peer; null while there is no plane.
        public PlaneArms Arms => _isInPlane && _vehicle != null ? _vehicle.Arms : null;

        private bool IsAble => _life.LifeState == PlayerLifeState.Alive && _life.IsFainted == false;

        [Inject]
        private void InjectDependencies(PlaneConfiguration configuration, IGameCameraService cameras, PlayerActionLockModel actionLock,
            IShotDeliveryContext shotDelivery) {
            _shotDelivery = shotDelivery;
            _configuration = configuration;
            _view = new LocalPlaneView(cameras, actionLock);
        }

        private void Awake() {
            _heldItemRelease = GetComponent<IHeldItemRelease>();
            _grapple = GetComponent<PlayerGrapple>();
            _seat = new PlaneSeat(_movable, _ragdollBody, _floating);
            _bodyChannel.OnPlaced += OnPlacedByServer;
            _bodyChannel.OnShifted += OnShifted;
        }

        private void OnDestroy() {
            _bodyChannel.OnPlaced -= OnPlacedByServer;
            _bodyChannel.OnShifted -= OnShifted;
            if (_vehicle != null)
                Destroy(_vehicle.gameObject);
        }

        public override void OnStopClient() {
            if (_isInPlane)
                Leave(true);
        }

        // The owner: the plane appears around the player, nose where they look.
        public void OwnerCall(Vector3 direction) {
            float lift = _movable.IsSupported ? _configuration.LiftFromFloor : 0f;
            CmdBoard(transform.position + Vector3.up * lift, Quaternion.LookRotation(direction));
        }

        // The barrel roll the pilot holds: -1 left, 1 right, 0 none.
        public void OwnerRoll(float side) =>
            _rollSide = side;

        public void OwnerLeave() =>
            CmdLeave();

        [Command]
        private void CmdBoard(Vector3 position, Quaternion rotation) {
            if (_ride.IsOn || IsAble == false || _movable.IsHeld)
                return;

            _heldItemRelease.ServerPutAway();
            _ride = new PlaneRide {
                Number = unchecked((byte)(_ride.Number + 1)), IsOn = true, Position = position, Rotation = rotation
            };
        }

        [Command]
        private void CmdLeave() =>
            ServerEnd();

        [Server]
        private void ServerEnd() {
            if (_ride.IsOn == false)
                return;

            PlaneRide ended = _ride;
            ended.IsOn = false;
            _ride = ended;
            if (IsAble)
                _heldItemRelease.ServerTakeOut();
        }

        private void Update() {
            if (_configuration == null || netIdentity == null || isClient == false && isServer == false)
                return;

            if (isServer && _ride.IsOn && IsAble == false)
                ServerEnd();

            bool isWanted = _ride.IsOn && _endedRide != _ride.Number;
            if (isWanted && _isInPlane == false)
                Board();
            else if (_isInPlane && (isWanted == false || _vehicle == null))
                Leave(true);

            if (_isInPlane && isOwned) {
                _vehicle.Arms.AimAt(_crosshair.GetPoint(_view.Eye, _vehicle.transform.position));
                _view.Lean(_rollSide, _vehicle.Bank);
            }

            if (_isInPlane && isOwned == false)
                _vehicle.Place(_copy.Step(new Pose(_vehicle.transform.position, _vehicle.transform.rotation),
                    NetworkTime.time, Time.deltaTime), _copy.Velocity);
        }

        private void FixedUpdate() {
            if (_isInPlane == false || isOwned == false || _vehicle == null)
                return;

            _vehicle.Fly(_view.Rotation, _rollSide, Time.fixedDeltaTime);
            SendPose();
        }

        private void LateUpdate() {
            if (_isInPlane == false || _vehicle == null)
                return;

            _vehicle.LevelPoints();
            _seat.Follow(_vehicle.Seat);
        }

        private void Board() {
            _isInPlane = true;
            _vehicle = Instantiate(_configuration.VehiclePrefab, _ride.Position, _ride.Rotation);
            _vehicle.HoldSeatRotation(transform.rotation);
            _vehicle.LevelPoints();
            _seat.Take(_vehicle.Seat);
            _vehicle.RopeHandle.Give(netIdentity);
            _grapple.Handle = _vehicle.RopeHandle;
            _weaponSync.Equip(_vehicle.Arms, _vehicle.Arms);
            if (isOwned) {
                _vehicle.BeginFlight(_configuration.Flight);
                _view.Begin(_vehicle, _configuration);
                _crosshair = new PlaneCrosshairAim(_shotDelivery.CreateRaycast(_configuration.AimLayers), netId,
                    _configuration.AimRange, _configuration.AimStartAhead);
                return;
            }

            _copy = new PlaneCopyMotion(_configuration.CopyCatchUpPerSecond, _configuration.CopySnapDistance);
            _vehicle.BeginCopy();
        }

        private void Leave(bool keepsSpeed) {
            _isInPlane = false;
            _grapple.Handle = null;
            _endedRide = _ride.Number;
            Vector3 velocity = Vector3.zero;
            if (isOwned) {
                // The look is kept relative to the body, so the body turns by what the view turned: the player goes on
                // looking where they flew.
                if (_vehicle != null) {
                    velocity = keepsSpeed ? _vehicle.Velocity * _configuration.ExitSpeedShare : Vector3.zero;
                    _movable.transform.Rotate(0f, _view.TurnedYaw, 0f, Space.World);
                }

                _view.End();
            }

            _seat.Release(velocity, IsAble);
            if (_vehicle != null) {
                _weaponSync.Unequip(_vehicle.Arms);
                Destroy(_vehicle.gameObject);
            }

            _vehicle = null;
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
            if (_isInPlane && isOwned == false)
                _copy.Receive(pose);
        }

        // The player is somewhere else now. The place is newer than the ride, so the plane goes without moving the body.
        private void OnPlacedByServer(byte _) {
            if (_isInPlane)
                Leave(false);

            if (isServer)
                ServerEnd();
        }

        private void OnShifted(Vector3 delta) {
            if (_isInPlane == false || _vehicle == null)
                return;

            _vehicle.Shift(delta);
            _copy?.Shift(delta);
        }
    }
}
