using Features.CharacterMovableModule.Scripts.Body;
using Features.CharacterMovableModule.Scripts.Landing;
using Features.CharacterMovableModule.Scripts.MovementControls;
using Features.CharacterMovableModule.Scripts.PlayerStats;
using Features.FloatingControllerModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.CharacterMovableModule.Scripts {
    public abstract class CharacterMovableBase : NetworkBehaviour {
        // A pull that comes and goes from step to step (the rope runs slack for a moment) is one pull.
        private const float PULL_FADE_SECONDS = 0.25f;

        [Header("Body")]
        [SerializeField] private Rigidbody _rb;
        [SerializeField] private FloatingController _floatingController;
        [SerializeField] private Transform _rotatablePart;
        [SerializeField] private PlayerStatEntity _stats;

        [SyncVar] private float _facingYaw;

        [Inject]
        private CharacterInputBuffer _input;
        private IMovementControls _ownInput;
        private IMovementControls _serverInput;
        private IMovementControls _remoteInput;
        private bool _hasRemoteLook;
        private float _remoteLookYaw;
        private float _lookPitch;
        private float _remoteLookPitch;
        private float _moveSpeed;
        private readonly JumpAndAirGravity _jump = new JumpAndAirGravity();
        private readonly JumpPush _jumpPush = new JumpPush();
        private readonly CatchSlide _catchSlide = new CatchSlide();
        private float _catchSlideDeceleration;
        private float _catchSlideSeconds;
        private IMovableBody _capsuleBody;
        private IMovableBody _drivenBody;
        private float _pulledUntil;
        private bool _isCarriedCopy;

        public Rigidbody Body => _rb;

        // What the movement pushes and the network copy corrects: the capsule, or another body put in by SetDrivenBody.
        public IMovableBody DrivenBody =>
            _drivenBody ?? (_capsuleBody ??= new CapsuleMovableBody(
                _rb, _floatingController, GetComponent<ICarrierRider>()));

        // The controls the body is simulated from on this peer: the keyboard of the owner, a copy's packets, or null.
        public IMovementControls ActiveControls => ActiveInput;

        // The look the body shows on this peer, degrees around the up axis: a copy's packet look while it has one.
        public float ShownLookYaw => _hasRemoteLook && SimulatesSelf == false ? _remoteLookYaw : _facingYaw;

        // The same up and down, degrees from the horizon, plus down. Not synced by itself: 0 on a copy with no packets.
        public float ShownLookPitch => _hasRemoteLook && SimulatesSelf == false ? _remoteLookPitch : _lookPitch;

        // Grows by one on every takeoff of this body (wraps at 255): the state packet carries it, so a remote copy sees
        // every jump even when the packet of that moment is lost.
        public byte JumpCount { get; private set; }

        // The synced look direction around the up axis, degrees.
        public float LookYaw => _facingYaw;

        // Up and down, on the peer that simulates the body, degrees from the horizon, plus down.
        public float LookPitch => _lookPitch;

        // The surface the body stands on when it is not a floor; the look is taken in its tilted frame.
        public SurfaceStance SurfaceStance { get; } = new();

        // The body comes down on a floor after a flight.
        public FloorLanding FloorLanding { get; } = new();

        // The body dives off a platform's edge.
        public PlatformDive PlatformDive { get; } = new();

        // Whether the body stands on something right now (the float probe's support).
        public bool IsSupported => HasSupport();

        // Whether this peer simulates the body itself and sends its state packets: the owner of a player's body, or the
        // server for a body nobody owns (an AI body). Every other peer runs a copy of it.
        public bool SimulatesSelf => BodySimulationAuthority.SimulatesSelf(netIdentity);

        // The controls this peer simulates the body from: its own keyboard or the AI's controls, a remote copy's
        // source, or none (the body is moved by someone else).
        private IMovementControls ActiveInput => SimulatesSelf ? OwnInput : _remoteInput;

        // The controls of the body this peer simulates itself: the owner's keyboard, made on first use (the input
        // buffer is injected after Awake), or on the server the AI's controls of a body nobody owns (null until set).
        // Null on peers that run a copy.
        public IMovementControls OwnInput {
            get {
                if (BodySimulationAuthority.IsServerBody(netIdentity))
                    return _serverInput;

                if (_ownInput == null && _input != null && isOwned)
                    _ownInput = new KeyboardMovementControls(_input, _stats);

                return _ownInput;
            }
        }

        // A ride or a seat holds the player in place (it moves the capsule itself): the movement does not walk the
        // body, and a body other than the capsule follows the capsule instead of leading it.
        public bool IsHeld { get; private set; }

        // What the holder stands on and moves with (the ship under a seat), or null on still ground. A body other than
        // the capsule rides it for the whole hold, so it stays with its seat even with nothing under its feet.
        public ICarrier HeldCarrier { get; private set; }

        public void SetHeld(bool isHeld, ICarrier carrier = null) {
            IsHeld = isHeld;
            HeldCarrier = isHeld ? carrier : null;
        }

        // The body drifts in open space (CharacterDrift moves it): weightless, and the movement neither walks nor jumps.
        public bool IsDrifting { get; private set; }

        // Drifting by itself in open space: no rope pulls it, it stands on no rock, dives and lands nowhere.
        public bool IsAdrift => IsDrifting && IsLaunched == false && SurfaceStance.IsActive == false
                                && FloorLanding.IsActive == false && PlatformDive.IsActive == false;

        public void SetDrifting(bool isDrifting) {
            IsDrifting = isDrifting;
            DrivenBody.SetWeightless(IsWeightless);
            if (isDrifting)
                _catchSlide.Cancel();
        }

        // The rope carries the body off the floor (GrappleLaunch on the owner, the packets on a copy): weightless, and the
        // movement neither walks, brakes nor jumps, until the body drifts in open space or the rope lets go.
        public bool IsLaunched { get; private set; }

        public void SetLaunched(bool isLaunched) {
            if (IsLaunched == isLaunched)
                return;

            IsLaunched = isLaunched;
            DrivenBody.SetWeightless(IsWeightless);
        }

        // The body goes over in a somersault onto a floor (FloorLandingWatch moves it): weightless, no walk, no support.
        public bool IsFlipping { get; private set; }

        public void SetFlipping(bool isFlipping) {
            if (IsFlipping == isFlipping)
                return;

            IsFlipping = isFlipping;
            DrivenBody.SetWeightless(IsWeightless);
        }

        private bool IsWeightless => IsDrifting || IsLaunched || IsFlipping;

        // How the slide after a catch brakes: at this deceleration for up to these seconds. Set on every peer, so a
        // copy slides like its owner.
        public void ConfigureCatchSlide(float deceleration, float seconds) {
            _catchSlideDeceleration = deceleration;
            _catchSlideSeconds = seconds;
        }

        // The ship caught this drifting body in the air (on the peer that simulates it): once the movement drives it on
        // the ground again, the speed it flew in with is braked softly (ConfigureCatchSlide), so it slides on over the
        // deck instead of stopping dead under the walk's brake.
        public void BeginCatchSlide() =>
            _catchSlide.Arm(_catchSlideDeceleration, _catchSlideSeconds);

        // The same soft brake after a landing, for up to these seconds; the player's first walk key takes it over: the
        // excess goes at this deceleration, and the slide does not come back when the key is let go.
        public void BeginLandedBrake(float seconds, float takeOverDeceleration) =>
            _catchSlide.Arm(_catchSlideDeceleration, seconds, takeOverDeceleration);

        // On a copy, every step: whether the owner's slide after a catch brakes in the packet the copy shows now.
        public void FollowCatchSlide(bool ownerSlides) =>
            _catchSlide.Follow(ownerSlides, _catchSlideDeceleration, _catchSlideSeconds);

        // Whether the last movement step braked the body as a slide after a catch (the owner sends it to copies).
        public bool IsCatchSliding => _catchSlide.IsSliding;

        // Something pulls the body along (the stretched rope), now or a moment ago: the owner sends it to the copies. Told
        // every physics step it pulls.
        public bool IsPulled => SimulatesSelf ? Time.fixedTime < _pulledUntil : _isCarriedCopy;

        public void ReportPull() =>
            _pulledUntil = Time.fixedTime + PULL_FADE_SECONDS;

        // On a copy, every step: its owner is pulled or drifts in the packet the copy shows now, so the copy's legs
        // neither brake it nor hold it to the floor it may still be over (the owner has left it already).
        public void FollowCarried(bool isCarried, bool ownerStands) {
            _isCarriedCopy = isCarried;
            if (isCarried && ownerStands == false)
                DrivenBody.PauseSupport();
        }

        // The body lies limp (a knockdown, e.g. an explosion): the movement neither walks nor jumps it until it is up.
        public bool IsKnockedDown { get; private set; }

        public void SetKnockedDown(bool isKnockedDown) =>
            IsKnockedDown = isKnockedDown;

        // Makes the movement drive another body instead of the capsule (null: the capsule again). A drifting player's
        // weightlessness moves over to the new body.
        public void SetDrivenBody(IMovableBody body) {
            if (IsWeightless)
                DrivenBody.SetWeightless(false);

            _drivenBody = body;
            if (IsWeightless)
                DrivenBody.SetWeightless(true);
        }

        public override void OnStartLocalPlayer() {
            _moveSpeed = ReadStat(PlayerStatType.WalkSpeed);
            _jump.RefillAirJumps(ExtraAirJumps);
        }

        // On a peer that does not own this body: simulate it as a copy from these controls (null: stop, the body is
        // moved by someone else again). The body must be dynamic for the simulation to move it.
        public void SetRemoteInput(IMovementControls source) {
            _remoteInput = source;
            if (source == null)
                return;

            _jump.RefillAirJumps(ExtraAirJumps);
        }

        // On the server, for a body nobody owns: the AI's controls it is simulated from (null: it stands without any).
        [Server]
        public void SetServerInput(IMovementControls source) {
            _serverInput = source;
            if (source == null)
                return;

            _jump.RefillAirJumps(ExtraAirJumps);
        }

        // On the server, for a body nobody owns: where the AI looks, degrees around the up axis. Copies get it through the
        // state packets like an owner's look.
        [Server]
        public void SetServerLook(float yaw) =>
            _facingYaw = yaw;

        // On the owner while the controls are blocked, when the camera does not turn the body (a scripted shot): where it
        // looks, degrees around the up axis. The other peers get it like any look.
        // The pitch is from the horizon, plus down: without it the head stays bowed as it was when the controls were blocked.
        public void SetOwnerLook(float yaw, float pitch) {
            if (isOwned == false)
                return;

            _facingYaw = yaw;
            _lookPitch = pitch;
        }

        // On a peer that does not own this body: the look to turn toward instead of the synced one, degrees around the
        // up axis and from the horizon, so a simulated copy turns at the same moment as it walks. ClearRemoteLook goes back
        // to the synced one.
        public void SetRemoteLook(float yaw, float pitch) {
            _remoteLookYaw = yaw;
            _remoteLookPitch = pitch;
            _hasRemoteLook = true;
        }

        public void ClearRemoteLook() =>
            _hasRemoteLook = false;

        private void Update() {
            IMovementControls source = ActiveInput;
            if (source == null)
                return;

            _jump.ReadInput(source.JumpHeld, source.ConsumeJumpPress(), HasSupport(), Time.deltaTime);
        }

        private void LateUpdate() {
            // A seat's view turns its player also while their controls are blocked (a telescope).
            if (isOwned && (IsHeld || _input.IsBlocked == false))
                CaptureFacingYaw();

            ApplyRotatableLook();
        }

        private void FixedUpdate() {
            if (_rb == null)
                return;

            // A body nobody simulates on this peer (a copy before its first state packet) or a kinematic one (seated)
            // does not move. Every simulated body, a remote copy too, pushes items by contact. A drifting body is moved
            // by its drift; a knocked down one only by physics.
            IMovementControls source = ActiveInput;
            if (source == null || DrivenBody.IsKinematic || IsHeld || IsWeightless || IsKnockedDown
                || IsPulled && SimulatesSelf == false)
                return;

            Simulate(source);
        }

        // One physics step of the body from its controls: walk or brake, then jump and the extra air gravity.
        private void Simulate(IMovementControls source) {
            if (source == null)
                return;

            Vector3 planar = Flatten(DrivenBody.Velocity);
            _moveSpeed = GroundSpeed(source.SprintHeld);

            Vector3 wish = ReadWishDirection(source);
            DrivePlanar(wish, planar);
            ApplyJumpAndAirGravity();
        }

        // How fast the body walks or sprints with the keys all the way down, meters per second.
        public float GroundSpeed(bool isSprinting) =>
            ReadStat(isSprinting ? PlayerStatType.SprintSpeed : PlayerStatType.WalkSpeed);

        private Vector3 ReadWishDirection(IMovementControls source) {
            Vector3 wish = source.ReadWish();
            if (HasSupport())
                wish = Vector3.ProjectOnPlane(wish, DrivenBody.SupportNormal);

            if (wish.sqrMagnitude > 1f)
                wish.Normalize();

            return wish;
        }

        private void DrivePlanar(Vector3 wish, Vector3 planar) {
            bool steering = wish.sqrMagnitude > 0.0001f;
            Vector3 desired;
            float rate;
            float forceCap;

            if (steering) {
                desired = wish * _moveSpeed;
                rate = ReadStat(PlayerStatType.Acceleration);
                forceCap = ReadStat(PlayerStatType.MaxDrive);
            }
            else {
                float speed = planar.magnitude;
                float window = Mathf.Max(ReadStat(PlayerStatType.HaltWindow), 0.01f);
                float deceleration = ReadStat(PlayerStatType.Deceleration);
                float distanceBrake = speed > 0.01f ? (speed * speed) / (2f * window) : deceleration;
                rate = Mathf.Max(deceleration, distanceBrake);
                forceCap = Mathf.Max(ReadStat(PlayerStatType.MaxBrake), rate);
                desired = Vector3.zero;
            }

            float airScale = HasSupport() ? 1f : ReadStat(PlayerStatType.AirControl);
            rate *= airScale;

            Vector3 next = NextPlanar(planar, desired, rate, airScale);
            Vector3 accel = (next - planar) / Time.fixedDeltaTime;
            accel.y = 0f;
            Vector3 drive = Vector3.ClampMagnitude(accel, forceCap);
            DrivenBody.AddAcceleration(drive);
        }

        // The planar velocity after this step: toward the wish at the walk's rate, or during a slide after a catch the
        // speed above the wish braked softly (the walk's rate still reaches the wish; with no key it is not used).
        private Vector3 NextPlanar(Vector3 planar, Vector3 desired, float rate, float airScale) {
            if (FloorLanding.IsSliding) {
                _catchSlide.Step(Time.fixedTime, HasSupport(), true);
                return FloorSlideMotion.Step(planar, new Vector3(desired.x, 0f, desired.z),
                    FloorLanding.SlideTurnPerSecond * airScale * Time.fixedDeltaTime,
                    FloorLanding.SlideBraking * airScale * Time.fixedDeltaTime);
            }

            _catchSlide.SetWalking(desired != Vector3.zero);
            bool isSliding = _catchSlide.Step(Time.fixedTime, HasSupport(), CatchSlideMotion.HasExcess(planar, desired));
            if (isSliding == false)
                return Vector3.MoveTowards(planar, desired, rate * Time.fixedDeltaTime);

            float brakeStep = _catchSlide.Deceleration * airScale * Time.fixedDeltaTime;
            return CatchSlideMotion.Step(planar, desired, rate * Time.fixedDeltaTime, brakeStep);
        }

        private void ApplyJumpAndAirGravity() {
            IMovableBody body = DrivenBody;
            if (body.SensesGround == false)
                return;

            JumpTuning tuning = JumpTuning.Read(_stats);
            bool supported = HasSupport();
            if (_jump.TryTakeoff(tuning, supported, body.Velocity.y, Physics.gravity.y, Time.fixedDeltaTime,
                    out float speedChange)) {
                body.PauseSupport();
                _jumpPush.Begin(speedChange, tuning.JumpPushSeconds);
                JumpCount = unchecked((byte)(JumpCount + 1));
            }

            if (_jumpPush.IsPushing) {
                PushOff(body, supported);
                return;
            }

            _jump.Land(tuning, supported, body.Velocity.y);
            if (supported)
                return;

            float extra = _jump.AirGravityExtra(tuning, body.Velocity.y);
            if (extra > 0f)
                body.AddAcceleration(Physics.gravity * extra);
        }

        // One step of the legs' push: this step's share of the takeoff speed, with the gravity of the step taken off
        // (the body already left the ground, so it falls meanwhile), so the push ends at the full takeoff speed and the
        // jump keeps its height. Neither landing nor the extra air gravity counts until the push is over.
        private void PushOff(IMovableBody body, bool supported) {
            float speed = _jumpPush.Step(Time.fixedDeltaTime);
            body.AddVelocityChange(new Vector3(0f, speed, 0f));
            if (supported == false)
                body.AddAcceleration(-Physics.gravity);
        }

        private void CaptureFacingYaw() {
            Transform cameraTransform = Camera.main != null ? Camera.main.transform : null;
            if (cameraTransform == null)
                return;

            Vector3 flat = Quaternion.Inverse(SurfaceStance.Tilt) * cameraTransform.forward;
            _lookPitch = -Mathf.Asin(Mathf.Clamp(flat.y, -1f, 1f)) * Mathf.Rad2Deg;
            flat.y = 0f;
            if (flat.sqrMagnitude < 0.0001f)
                return;

            float yaw = Quaternion.LookRotation(flat.normalized, Vector3.up).eulerAngles.y;
            if (Mathf.Abs(Mathf.DeltaAngle(_facingYaw, yaw)) < 0.25f)
                return;

            _facingYaw = yaw;
        }

        private void ApplyRotatableLook() {
            if (_rotatablePart == null)
                return;

            float yaw = ShownLookYaw;
            Quaternion target = Quaternion.Euler(0f, yaw, 0f);
            float t = 1f - Mathf.Exp(-ReadStat(PlayerStatType.LookTurnRate) * Time.deltaTime);
            _rotatablePart.rotation = Quaternion.Slerp(_rotatablePart.rotation, target, t);
        }

        private static Vector3 Flatten(Vector3 velocity) {
            return new Vector3(velocity.x, 0f, velocity.z);
        }

        private bool HasSupport() {
            return DrivenBody.HasSupport;
        }

        private float ReadStat(PlayerStatType type) =>
            _stats.Read(type);

        private int ExtraAirJumps =>
            Mathf.RoundToInt(ReadStat(PlayerStatType.ExtraAirJumps));
    }
}
