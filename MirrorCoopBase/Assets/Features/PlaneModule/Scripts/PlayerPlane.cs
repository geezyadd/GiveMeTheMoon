using Features.AudioModule;
using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Models;
using Features.FloatingControllerModule;
using Features.GrabModule.Scripts;
using Features.GrappleModule;
using Features.HintModule.Contracts;
using Features.PlayerBodyModule;
using Features.PlayerLifeModule.Scripts;
using Features.PlayerReplicaModule;
using Features.ScreenShakeModule;
using Features.UpgradeModule;
using Features.VfxModule;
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
        // The server takes a call this much before the cooldown is over: messages do not arrive evenly.
        private const float EarlySeconds = 0.3f;

        [SerializeField] private CharacterMovableBase _movable;
        [SerializeField] private FloatingController _floating;
        [SerializeField] private PlayerRagdollBody _ragdollBody;
        [SerializeField] private PlayerLifeBody _life;
        [SerializeField] private BodyStateChannel _bodyChannel;
        [SerializeField] private WeaponHolderSync _weaponSync;
        [SerializeField] private EmptyPlane _empty;

        [SyncVar] private PlaneRide _ride;

        private PlaneConfiguration _configuration;
        private GrappleConfiguration _ropeLook;
        private LocalPlaneView _view;
        private LocalPlaneSkill _skill;
        private PlayerUpgrades _upgrades;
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
        // The pilot's peer: the spinning plane the player climbs out of; the view is a shot of that and of the jump.
        private PlaneVehicle _viewedEmpty;
        private IAudioService _audio;
        private Vector3 _hipsFromBody;
        private PlaneApproach _approach;
        private PlaneCopyMotion _copy;
        private PlanePhase _phase;
        private int _endedRide = -1;
        private float _calledUntil;
        private float _nextPoseTime;
        private float _rollSide;
        private bool _isBoosting;
        private PlaneNearMiss _nearMiss;

        // On this peer the player flies a plane now; not while they get in or jump out.
        public bool IsInPlane => _phase == PlanePhase.Flying;
        // The plane's weapons on this peer; null while there is no plane to fly.
        public PlaneArms Arms => IsInPlane && _vehicle != null ? _vehicle.Arms : null;

        // The plane this player flies on this peer; null while they do not.
        public PlaneVehicle Vehicle => IsInPlane ? _vehicle : null;
        public Vector3 PlaneVelocity => isOwned ? _vehicle.Velocity : _copy.Velocity;
        public byte RideNumber => _ride.Number;
        public bool IsRideOn => _ride.IsOn;
        // The plane of the ride that is on, or of the last one.
        public PlaneModel Model => _configuration.Models[_ride.Model];
        private int OwnedIndex => PlaneModelChoice.BestOf(_configuration.Models, _upgrades);
        private bool IsBought => OwnedIndex != PlaneModelChoice.None;
        // The one the next call brings.
        private PlaneModel OwnedModel => _configuration.Models[OwnedIndex];
        private float FlightSeconds => _upgrades.ValueOf(_configuration.Skill.TimeUpgrade);
        // Bought, and the cooldown is over.
        public bool IsReady => IsBought && NetworkTime.time >= PlaneRideRule.ReadyAt(_ride, _configuration.Skill.CooldownSeconds);

        private bool IsAble => _life.LifeState == PlayerLifeState.Alive && _life.IsFainted == false;
        private float RideSeconds => Mathf.Max(0f, (float)(NetworkTime.time - _ride.StartTime));

        [Inject]
        private void InjectDependencies(PlaneConfiguration configuration, GrappleConfiguration ropeLook, IGameCameraService cameras,
            PlayerActionLockModel actionLock, PlayerControlBlockModel controlBlock, CameraLookLockModel lookLock,
            IShotDeliveryContext shotDelivery, ScreenShakeModel screenShake,
            CameraFieldOfViewModel fieldOfView, IScreenShakeService shakes, IVfxService vfx, LocalPlaneSkillModel skill, FlightHintModel hints,
            IAudioService audio) {
            _audio = audio;
            _upgrades = GetComponent<PlayerUpgrades>();
            _skill = new LocalPlaneSkill(configuration, skill, hints, _upgrades);
            _nearMiss = new PlaneNearMiss(configuration.NearMiss, configuration.AimLayers, vfx, shakes);
            _shotDelivery = shotDelivery;
            _configuration = configuration;
            _ropeLook = ropeLook;
            _view = new LocalPlaneView(cameras, actionLock, lookLock, screenShake, fieldOfView);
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
            if (isOwned)
                _view?.Discard();
            _pilot?.Discard();
            _return?.End();
            if (_vehicle != null)
                Destroy(_vehicle.gameObject);
        }

        public override void OnStopClient() {
            if (_phase != PlanePhase.None)
                Stop(true);

            EndView();
            FinishReturn();
            _lock?.Set(false);
            if (isOwned)
                _skill?.End();
        }

        // The owner: the plane comes from behind along this direction. The controls are off from this moment.
        public void OwnerCall(Vector3 direction) {
            Vector3 velocity = _movable.DrivenBody.Velocity;
            PlaneRide call = new() {
                Position = transform.position, Rotation = Quaternion.LookRotation(direction), IsStanding = _movable.IsSupported,
                Velocity = _movable.IsSupported ? Vector3.ProjectOnPlane(velocity, Vector3.up) : velocity
            };
            call = PlanePassage.Choose(call, _configuration.AimLayers, _configuration.Boarding, OwnedModel.Flight.Speed);
            _calledUntil = Time.time + CallTimeoutSeconds;
            _lock.Set(true);
            CmdBoard(call);
        }

        // The barrel roll the pilot holds: -1 left, 1 right, 0 none.
        public void OwnerRoll(float side) =>
            _rollSide = side;

        public void OwnerBoost(bool isHeld) =>
            _isBoosting = isHeld;

        public void OwnerLeave() =>
            CmdLeave();

        [Command]
        private void CmdBoard(PlaneRide call) {
            if (IsBought == false || _ride.IsOn || _phase != PlanePhase.None || IsAble == false || _movable.IsHeld
                || NetworkTime.time + EarlySeconds < PlaneRideRule.ReadyAt(_ride, _configuration.Skill.CooldownSeconds))
                return;

            // One plane a player: the last one's hits are not to be counted for the new one.
            _empty.ServerBurst(_empty.Vehicle != null ? _empty.Vehicle.transform.position : default);
            _heldItemRelease.ServerPutAway();
            call.Number = unchecked((byte)(_ride.Number + 1));
            call.Model = (byte)OwnedIndex;
            call.IsOn = true;
            call.HasJumpedOut = false;
            call.HasCrashed = false;
            call.StartTime = NetworkTime.time;
            call.EndTime = 0d;
            call.FlightSeconds = FlightSeconds;
            _ride = call;
        }

        [Command]
        private void CmdLeave() =>
            ServerEnd(true);

        [Server]
        public void ServerCrash() =>
            ServerEnd(false, true);

        [Server]
        private void ServerEnd(bool hasJumpedOut, bool hasCrashed = false) {
            if (_ride.IsOn == false)
                return;

            PlaneRide ended = _ride;
            ended.IsOn = false;
            ended.EndTime = NetworkTime.time;
            ended.HasJumpedOut = hasJumpedOut;
            ended.HasCrashed = hasCrashed;
            _ride = ended;
            if (IsAble)
                _heldItemRelease.ServerTakeOut();
        }

        private void Update() {
            if (_configuration == null || netIdentity == null || isClient == false && isServer == false)
                return;

            if (isServer && _ride.IsOn && IsAble == false)
                ServerEnd(false);
            // The time is up: the pilot jumps out as if they had pressed the key.
            if (isServer && _ride.IsOn && NetworkTime.time >= PlaneRideRule.TimeUpAt(_ride, _configuration.Boarding.Seconds))
                ServerEnd(true);

            if (_viewedEmpty != null && IsAble == false)
                EndView();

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
                _view.Widen(Vehicle != null ? _vehicle.Look.BoostShare : 0f);
            if (isOwned)
                _skill.Show(_ride, Vehicle);
            if (isOwned)
                _lock.Set(_phase == PlanePhase.Boarding || _phase == PlanePhase.JumpingOut
                          || _phase == PlanePhase.None && Time.time < _calledUntil);
        }

        private void FixedUpdate() {
            if (IsInPlane == false || isOwned == false || _vehicle == null)
                return;

            bool isBoosting = _skill.StepBoost(_isBoosting && _vehicle.IsSpiralling == false, Time.fixedDeltaTime);
            _vehicle.Fly(_view.Rotation, _rollSide, isBoosting, Time.fixedDeltaTime);
            _nearMiss.Step(_vehicle.Body, _vehicle.Velocity);
            SendPose();
        }

        private void LateUpdate() {
            if (_phase == PlanePhase.JumpingOut) {
                if (_pilot.IsOffPlane == false && _empty.Vehicle == null) {
                    _hipsFromBody = _pilot.Hips - transform.position;
                    EndRide(_pilot.Velocity * -_configuration.Damage.BlownOffShare);
                    return;
                }

                bool isOver = _pilot.StepJump(Time.deltaTime);
                _hipsFromBody = _pilot.Hips - transform.position;
                StepExitShot(_pilot.IsOffPlane);
                if (isOver)
                    EndRide(_pilot.Velocity);
                return;
            }

            StepExitShot(true);
            if (_return != null && _return.Step())
                _return = null;

            if (_phase == PlanePhase.None || _vehicle == null)
                return;

            _vehicle.LevelView();
            if (_phase == PlanePhase.Boarding)
                _pilot.StepBoarding(RideSeconds, _ride.IsStanding, _approach.Drift(RideSeconds - _begunAt), _vehicle);
            else
                _pilot.StepFlying(_vehicle);
            if (isOwned && IsInPlane && _view.IsOn)
                _view.Follow(_vehicle);
        }

        private void Begin() {
            EndView();
            FinishReturn();
            _phase = PlanePhase.Boarding;
            _calledUntil = 0f;
            _approach = new PlaneApproach(_ride, _configuration.Boarding, Model.Flight.Speed);
            _begunAt = RideSeconds;
            Pose pose = _approach.PoseAt(_begunAt);
            _vehicle = Instantiate(Model.VehiclePrefab, pose.position, pose.rotation);
            _vehicle.BeginApproach();
            _vehicle.EngineSound.Begin(_audio);
            PlaneRocketSettings rockets = _configuration.Rockets;
            _vehicle.Arms.RocketRack.Mount(Model.HasRockets ? Mathf.RoundToInt(_upgrades.ValueOf(rockets.CountUpgrade)) : 0,
                _upgrades.ValueOf(rockets.ReloadUpgrade));
            _vehicle.Appear(_configuration.Dissolve, _configuration.AimLayers, _begunAt);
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
            if (_vehicle.Canopy != null && isIn == false && seconds >= _configuration.Boarding.CanopyFrom)
                _vehicle.Canopy.Open();
            if (isIn)
                TakeOff(pose, shown);
        }

        private void TakeOff(Pose pose, float shown) {
            _phase = PlanePhase.Flying;
            if (_vehicle.Canopy != null)
                _vehicle.Canopy.Close();
            _vehicle.RopeHandle.Give(netIdentity);
            _grapple.Handle = _vehicle.RopeHandle;
            _weaponSync.Equip(_vehicle.Arms, _vehicle.Arms);
            if (isOwned) {
                _vehicle.BeginFlight(Model.Flight);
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
            _vehicle.Look.BoostShare = Model.Flight.BoostShareAt((isOwned ? _vehicle.ShownVelocity : PlaneVelocity).magnitude);
            if (isOwned) {
                _vehicle.Arms.AimAt(_crosshair.GetPoint(_view.Eye, _vehicle.transform.position));
                if (_vehicle.IsSpiralling && _view.IsFixed == false)
                    _view.FixTo(_vehicle, _configuration.Damage.SpiralViewSeconds);
                _view.Lean(_view.IsFixed ? 0f : _rollSide, _view.IsFixed ? 0f : _vehicle.Bank);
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
            Vector3 velocity = PlaneVelocity;
            // The pilot jumps facing where they look; on the other peers that is about where the plane flies.
            float yaw = (isOwned ? _view.Rotation : _vehicle.transform.rotation).eulerAngles.y;
            _pilot.BeginJump(_vehicle, velocity, _configuration.ExitSpeedShare, yaw);
            PlaneVehicle empty = _vehicle;
            if (empty.Canopy != null)
                empty.Canopy.ThrowOpen();
            if (isOwned && (empty.IsSpiralling || Model.ExitShot.IsAlwaysShown)) {
                if (_view.IsFixed == false)
                    _view.FixTo(empty, _configuration.Damage.SpiralViewSeconds);
                _view.BeginExitShot(empty, Model.ExitShot, _configuration.Damage);
                _viewedEmpty = empty;
            }

            LeavePlane();
            _empty.Take(empty, velocity, _ride.Number);
            _phase = PlanePhase.JumpingOut;
        }

        // Every frame, after the plane and the player have moved. The camera glides over to the player from this shot, so it
        // goes on until the plane is gone.
        private void StepExitShot(bool isOffPlane) {
            if (_viewedEmpty == null)
                return;

            _view.StepExitShot(_viewedEmpty, transform.position + _hipsFromBody, isOffPlane);
            _view.Lean(0f, 0f);
            _view.Move(_viewedEmpty);
            if (_view.IsOn && _view.IsExitShotOver)
                _view.End();
        }

        private void EndView() {
            _viewedEmpty = null;
            if (isOwned && _view.IsOn)
                _view.End();
        }

        // The ride is over at once, with no jump.
        private void Stop(bool keepsSpeed) {
            Vector3 velocity = keepsSpeed && isOwned && IsInPlane && _vehicle != null
                ? _vehicle.Velocity * _configuration.ExitSpeedShare
                : Vector3.zero;
            PlaneVehicle vehicle = _vehicle;
            if (vehicle != null && _ride.HasCrashed && IsInPlane)
                vehicle.ShowBurst(PlaneVelocity, _configuration);

            EndView();
            LeavePlane();
            if (vehicle != null)
                Destroy(vehicle.gameObject);

            EndRide(velocity);
        }

        private void LeavePlane() {
            _endedRide = _ride.Number;
            _grapple.Handle = null;
            if (_viewedEmpty == null)
                EndView();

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

            EndView();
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
