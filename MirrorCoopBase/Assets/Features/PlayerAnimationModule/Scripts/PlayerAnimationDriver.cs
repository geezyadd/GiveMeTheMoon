using Features.ActiveRagdollModule;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Landing;
using Features.CharacterMovableModule.Scripts.MovementControls;
using UnityEngine;
using Zenject;

namespace Features.PlayerAnimationModule {
    // Sets the player's animator parameters every frame, on every peer that simulates the body (the owner's own and the
    // copies of the others), from that peer's controls and ground sensor; nothing extra goes over the network.
    // - MoveX / MoveZ: the speed the keys ask for, meters per second (the walk input times the walk or sprint speed), seen from the body's facing (the shown look), not the measured speed (on a moving,
    //   rocking carrier the body always drifts a little and would shuffle); weak input is cut so the idle stays still;
    //   a held player (a seat) stands still; on a rock's surface the walk is the stance's (SurfaceStance.Walk).
    //   After a landing with speed left (FloorLanding.IsRunningOut) and no key held, the legs run at the body's speed.
    // - MoveSpeed: the clips play faster only for a body faster than the fastest clip that way (StrideSpeeds).
    // - A standing body that turns with the look steps round, foot by foot (TurnStepPose, over the sampled pose).
    // - The head turns to where the player looks (HeadLookPose, over the sampled pose), adrift too, except in a flight on the rope, a dive, a landing and an emote.
    // - Fly: the body has been off the ground for the configured delay; never while held or standing on a rock's surface. The fall layer's weight
    //   fades in with it and out when it is off.
    // - A flight known to be long (LongFlight, from FlightSecondsLeft) shows, by chance (FlightPosePick, the same on every
    //   peer), a random flight pose (LongFlightPose) over the fall as soon as the body is off the ground, with no Fly delay; it goes out just before the body lands.
    // - Leaving a floor on the rope (the movement's IsLaunched) or hopping off a rock (SurfaceStance.IsPushingOff) shows the jump start once over the flight (JumpStartPose); a hop to a near rock shows the tuck instead (LandingPose).
    // - Running or jumping fast off a platform's edge shows a random dive (DiveStart, DivePose); so does a throw in open space (PlayDive).
    // - Landing on a floor after a flight (the movement's FloorLanding) shows a random somersault and the landing (LandingPose).
    // - An action's trigger (an attack's, from the AttackModule's Attacker; an emote's, from the EmoteModule's
    //   EmotePlayer) fires through Play while the animator runs; ResetTrigger takes back one not taken yet.
    // - HoldPose: the whole pose stops for a moment (a blow's hit stop), then plays on.
    // IsWalking and IsFlying tell others what the last update saw (an emote stops on them).
    // Works only while the ragdoll is awake (its animator is on): the ragdoll samples the animator once a physics step
    // (AnimatedPoseSampler), so the values apply from the next step.
    public sealed class PlayerAnimationDriver : MonoBehaviour {
        [SerializeField] private CharacterMovableBase _movable;
        [SerializeField] private RagdollBody _ragdoll;

        private readonly AirborneDelay _airborneDelay = new();
        private readonly LongFlight _longFlight = new();

        private PlayerAnimationConfiguration _configuration;
        private Animator _animator;
        private AnimatedPoseSampler _sampler;
        private RagdollGroundSensor _ground;
        private AnimatorLayerFade _flyFade;
        private LongFlightPose _longFlightPose;
        private JumpStartPose _jumpStart;
        private LandingPose _landingPose;
        private BodyTurn _bodyTurn;
        private readonly DiveStart _diveStart = new();
        private DivePose _dive;
        private Vector3? _askedDive;
        private TurnStepPose _turnSteps;
        private HeadLookPose _headLook;
        private int _emoteLayer;
        private float _holdLeft;
        private bool _isInAir;

        // Whether the animator runs, so an action played now shows (the ragdoll is awake).
        public bool CanPlay => _animator != null && _animator.isActiveAndEnabled;

        // The walk input was above the idle cutoff at the last update.
        public bool IsWalking { get; private set; }

        // Fly was on at the last update.
        public bool IsFlying { get; private set; }

        // How long the body still has to fly to where it is going, seconds; 0 when it flies nowhere. Whoever makes the
        // player fly sets it (the rope); a long enough flight shows the flight dance.
        public float FlightSecondsLeft { get; set; }

        // The flight shows no flight pose: it is too short for it and what comes after it. Set by whoever makes the player fly.
        public bool IsFlightPoseHeldBack { get; set; }

        // Tells one flight from another, the same on every peer: it picks the flight's random pose and the somersault it lands with.
        public int FlightSeed { get; set; }

        [Inject]
        private void Construct(PlayerAnimationConfiguration configuration) =>
            _configuration = configuration;

        private void Awake() {
            AnimatedPoseSampler sampler = _ragdoll.GetComponent<AnimatedPoseSampler>();
            _animator = sampler != null && sampler.Animator != null
                ? sampler.Animator
                : _ragdoll.GetComponentInChildren<Animator>();
            _ground = _ragdoll.GetComponent<RagdollGroundSensor>();
            _flyFade = new AnimatorLayerFade(_animator, PlayerAnimatorParameters.FlyLayerName);
            _jumpStart = new JumpStartPose(_animator);
            _dive = new DivePose(_animator);
            _bodyTurn = new BodyTurn(_animator);
            _emoteLayer = _animator.GetLayerIndex(PlayerAnimatorParameters.EmoteLayerName);
            _sampler = sampler;
        }

        private void OnDestroy() {
            _turnSteps?.Dispose();
            _headLook?.Dispose();
        }

        private void Update() {
            TickHold(Time.deltaTime);
            if (_ragdoll == null || _animator == null || _animator.isActiveAndEnabled == false) {
                _airborneDelay.Reset();
                _longFlight.Reset();
                _dive?.Stop(_movable.PlatformDive);
                IsWalking = false;
                IsFlying = false;
                _isInAir = false;
                return;
            }

            float deltaTime = Time.deltaTime;
            SetWalk(deltaTime);
            _isInAir = _movable.IsHeld == false && _ground.IsGrounded == false
                           && _movable.SurfaceStance.IsStanding == false;
            // A flight known to be long is no step or bump: there is nothing to wait for.
            float flyDelay = FlightSecondsLeft >= _configuration.LongFlyMinSeconds ? 0f : _configuration.FlyDelaySeconds;
            bool isFlying = _airborneDelay.Step(_isInAir, flyDelay, deltaTime);
            IsFlying = isFlying;
            _animator.SetBool(PlayerAnimatorParameters.Fly, isFlying);
            _flyFade.Step(isFlying, _configuration.FlyBlendInSeconds, _configuration.FlyBlendOutSeconds, deltaTime);
            ShowLongFlight(isFlying, deltaTime);
            if (_jumpStart.Step(_movable.IsLaunched || _movable.SurfaceStance.IsPushingOff, _configuration, deltaTime))
                SmoothOver(_configuration.FlightSmoothSeconds);

            ShowTurnSteps(_isInAir);
            ShowHeadLook();
        }

        // The clips that turn the whole body go on by the physics step the pose is sampled at: moved on by frames, the pose
        // turned by two frames in one step and by none in the next, and the body shook.
        private void FixedUpdate() {
            if (_ragdoll == null || CanPlay == false)
                return;

            ShowDive(_isInAir, Time.fixedDeltaTime);
            // The configuration comes after Awake, so the pose is made here.
            _landingPose ??= new LandingPose(_animator, _configuration.LandingFlips.Count, _configuration.RockHopClips.Count);
            SurfaceStance stance = _movable.SurfaceStance;
            FloorLanding landing = stance.Landing.IsActive ? stance.Landing : _movable.FloorLanding;
            Quaternion bodyTurn = _bodyTurn.From(landing.FacingYaw ?? _movable.ShownLookYaw,
                stance.Landing.IsActive ? stance.Tilt : Quaternion.identity);
            if (_landingPose.Step(landing, FlightSeed, bodyTurn, _configuration, Time.fixedDeltaTime))
                SmoothOver(landing.IsFlipping && landing.IsTurnedByClip
                    ? _configuration.FlightSmoothSeconds
                    : stance.IsHopping == false ? _configuration.LandingSmoothSeconds
                    : landing.IsSettling ? _configuration.FlipToLandingSeconds : _configuration.HopSmoothSeconds);
        }

        private void SmoothOver(float seconds) {
            if (_sampler != null)
                _sampler.SmoothOver(seconds);
        }

        // Off a platform's edge at a run, by itself: the rope, a rock or a floor ahead have poses of their own.
        private void ShowDive(bool isInAir, float deltaTime) {
            bool canDive = isInAir && _movable.IsLaunched == false && _movable.IsPulled == false && FlightSecondsLeft <= 0f
                           && _movable.IsKnockedDown == false && _movable.SurfaceStance.IsActive == false
                           && _movable.FloorLanding.IsActive == false;
            if (_diveStart.Step(isInAir, canDive, _ragdoll.Root.Rigidbody.position, _ragdoll.AverageVelocity, _configuration.Dive, deltaTime))
                BeginDive(null);

            // Pulled by the rope or landing just now: the throw shows no dive, now or later.
            if (_askedDive.HasValue && canDive) {
                _diveStart.Spend();
                BeginDive(_askedDive);
            }

            _askedDive = null;

            if (_dive.Step(canDive, _movable.PlatformDive, _configuration.Dive, deltaTime))
                SmoothOver(_movable.PlatformDive.IsActive ? _configuration.FlightSmoothSeconds : _configuration.Dive.OutSmoothSeconds);
        }

        private void BeginDive(Vector3? direction) {
            _movable.PlatformDive.Aim(direction);
            _dive.Begin(_configuration.Dive, direction.HasValue);
        }

        // Something throws the body that way in open space (the backpack): it dives along, each time anew.
        public void PlayDive(Vector3 direction) =>
            _askedDive = direction;

        // The configuration comes after Awake, so the pose is made here.
        private void ShowTurnSteps(bool isInAir) {
            if (_sampler == null)
                return;

            _turnSteps ??= new TurnStepPose(_sampler, _animator, _configuration.TurnSteps);
            _turnSteps.SetCarrier(_movable.DrivenBody?.Rider?.Carrier);
            _turnSteps.IsStanding = isInAir == false && IsWalking == false && _movable.IsHeld == false
                                    && _movable.SurfaceStance.IsStanding == false
                                    && _movable.FloorLanding.IsActive == false;
        }

        private void ShowHeadLook() {
            if (_sampler == null)
                return;

            _headLook ??= new HeadLookPose(_sampler, _ragdoll, _animator, _movable, _configuration.HeadLook);
            bool isAdrift = _movable.IsAdrift;
            _headLook.IsWeightless = isAdrift;
            _headLook.IsLooking = (isAdrift ? FlightSecondsLeft <= 0f : _movable.IsDrifting == false && _movable.IsLaunched == false)
                                  && _movable.FloorLanding.IsActive == false && _movable.PlatformDive.IsActive == false
                                  && _movable.SurfaceStance.Landing.IsActive == false
                                  && IsShowingEmote() == false;
        }

        private bool IsShowingEmote() =>
            _emoteLayer >= 0 && _animator.GetCurrentAnimatorStateInfo(_emoteLayer).shortNameHash
            != PlayerAnimatorParameters.EmptyState;

        // Fires an action's trigger (an attack's, an emote's); nothing while the animator does not run.
        public void Play(int triggerHash) {
            if (CanPlay)
                _animator.SetTrigger(triggerHash);
        }

        // Sets a float parameter at once (an action's aim); nothing while the animator does not run.
        public void SetFloat(int parameterHash, float value) {
            if (CanPlay)
                _animator.SetFloat(parameterHash, value);
        }

        // Stops the animator for this long (a hit stop); a longer hold already running is kept.
        public void HoldPose(float seconds) {
            if (_animator == null || seconds <= 0f)
                return;

            _holdLeft = Mathf.Max(_holdLeft, seconds);
            _animator.speed = 0f;
        }

        private void TickHold(float deltaTime) {
            if (_holdLeft <= 0f || _animator == null)
                return;

            _holdLeft -= deltaTime;
            if (_holdLeft <= 0f)
                _animator.speed = 1f;
        }

        // Takes back a trigger fired but not taken by a transition yet; nothing while the animator does not run.
        public void ResetTrigger(int triggerHash) {
            if (CanPlay)
                _animator.ResetTrigger(triggerHash);
        }

        // A long flight may show a flight pose over the fall from its start, until just before the body lands on something.
        private void ShowLongFlight(bool isFlying, float deltaTime) {
            bool canDance = isFlying && IsFlightPoseHeldBack == false && FlightSecondsLeft > 0f && _movable.FloorLanding.IsActive == false
                            && _movable.SurfaceStance.Landing.IsActive == false
                            && FlightPosePick.IsShown(FlightSeed, _configuration.FlightPoseChance);
            Vector3 velocity = canDance ? _ragdoll.AverageVelocity : Vector3.zero;
            bool isLong = _longFlight.Step(
                canDance, FlightSecondsLeft, velocity.magnitude, _configuration.LongFlyLimits, deltaTime);
            // The configuration comes after Awake, so the pose is made here.
            _longFlightPose ??= new LongFlightPose(_animator, _configuration.FlightPoses.Count);
            if (_longFlightPose.Step(isLong, FlightSeed, _configuration, deltaTime))
                SmoothOver(_configuration.FlightSmoothSeconds);
        }

        private void SetWalk(float deltaTime) {
            IMovementControls controls = _movable.IsHeld ? null : _movable.ActiveControls;
            SurfaceStance stance = _movable.SurfaceStance;
            // A body coming down on a floor faces where it flies, not where it looks.
            float facingYaw = _movable.FloorLanding.FacingYaw ?? _movable.ShownLookYaw;
            Vector2 walk = controls != null
                ? LocomotionDirection.Local(stance.IsStanding ? stance.Walk : controls.ReadWish(), facingYaw, _configuration.ForwardIdleCutoff)
                : Vector2.zero;
            walk *= _movable.GroundSpeed(controls != null && controls.SprintHeld);
            if (walk == Vector2.zero && _movable.FloorLanding.IsRunningOut)
                walk = LocomotionDirection.LocalVelocity(_movable.DrivenBody.Velocity, facingYaw);
            IsWalking = walk != Vector2.zero;
            float damping = _configuration.ForwardDampingSeconds;
            _animator.SetFloat(PlayerAnimatorParameters.MoveX, walk.x, damping, deltaTime);
            _animator.SetFloat(PlayerAnimatorParameters.MoveZ, walk.y, damping, deltaTime);
            float speed = _configuration.StrideSpeeds.PlaybackSpeed(walk);
            _animator.SetFloat(PlayerAnimatorParameters.MoveSpeed, speed, _configuration.PlaybackSpeedDampingSeconds, deltaTime);
        }
    }
}
