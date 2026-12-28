using Features.ActiveRagdollModule;
using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Drift;
using Features.CharacterMovableModule.Scripts.Landing;
using Features.FloatingControllerModule;
using Features.GameCoreModule.Contracts;
using Features.PlayerAnimationModule;
using Features.PlayerReplicaModule;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace Features.PlayerBodyModule {
    // The player's own movement walks with the ragdoll instead of the capsule. Asleep the ragdoll is a kinematic,
    // collision-free part of the model inside the capsule. Awake it leaves the capsule (physical limbs cannot live
    // inside a moving rigidbody), the movement pushes it, and the capsule turns kinematic, without its colliders, and
    // follows its root limb, so the camera, the network and everything else that looks at the capsule keep working.
    // The owner's body is awake, and so is a copy of another player's body while this peer simulates it from that
    // player's packets; otherwise (the old network body) it stays asleep. A suspended body (a dead player) sleeps and
    // is not drawn.
    // While a ride or a seat holds the player, the capsule leads instead: the ragdoll stands where the capsule is.
    // Awake, the ragdoll lives in the persistent scene like the players (the player destroys it with itself), and a
    // teleport of the capsule (a spawn, a map change) takes it along. Runs before everything that reads the body this
    // step (the movement, the network), after the carriers have taken this step's pose.
    [DefaultExecutionOrder(-190)]
    public sealed class PlayerRagdollBody : MonoBehaviour {
        // While the ragdoll leads, only it moves the capsule, and the capsule ends each step exactly where it was put.
        // Found farther than this from there, someone else moved it (a respawn, a map change, a world shift).
        private const float TeleportDistance = 0.01f;
        // Longer than any death: falling asleep ends the limpness (GetUpAnew).
        private const float LimpUntilGetUpSeconds = 3600f;

        [SerializeField] private CharacterMovableBase _movable;
        [SerializeField] private Rigidbody _capsule;
        [SerializeField] private FloatingController _floatingController;
        [SerializeField] private RagdollBody _ragdoll;
        [SerializeField] private BodyCopyDriver _copyDriver;
        [SerializeField] private CharacterDrift _drift;

        private readonly CharacterDriftHeadFirstTurn _headFirstTurn = new();
        private BodyStateChannel _channel;
        private RagdollBodyParts _parts;
        private RagdollMovableBody _movableBody;
        private CapsuleColliders _capsuleColliders;
        private Renderer[] _modelRenderers;
        private Transform _home;
        private Vector3 _homeLocalPosition;
        private Quaternion _homeLocalRotation;
        private Vector3 _homeLocalScale;
        private Vector3 _capsuleOffset;
        private Vector3 _lastPlacedCapsule;
        // Temporary [BodySplit] diagnostics: the capsule-to-root distance in the rest pose, and when the split was last
        // reported, so a capsule that walks apart from the visible body shows in a build's player log.
        private float _restOffsetLength;
        private float _nextSplitReportTime;
        private bool _isAwake;
        private bool _isSuspended;
        private bool _wasHeld;
        // The pose has turned all the way to the rock its feet are bound for.
        private bool _isOnStance;
        private CameraCarryTurnModel _cameraCarryTurnModel;
        private FloorLandingConfiguration _landingConfiguration;
        private IGameCameraService _cameras;
        private PlayerAnimationConfiguration _animationConfiguration;
        private StandingBodyTurn _standingTurn;
        private SlipperyLimbs _slipperyLimbs;
        private readonly FloorFlipTurn _flipTurn = new();
        private readonly HopTurn _hopTurn = new();
        private readonly DiveFacing _diveFacing = new();
        private bool _isShowingFlip;
        private float _shownYaw;
        private bool _isRockFlip;
        private bool _hasDrawnYaw;
        private float _lastDrawnYaw;

        public bool IsAwake => _isAwake;
        // The drawn model with its bones; asleep, whoever wakes the body may pose them, and it goes on from that pose.
        public Transform Model => _ragdoll.transform;

        [Inject]
        private void Construct(CameraCarryTurnModel cameraCarryTurnModel, FloorLandingConfiguration landingConfiguration,
            IGameCameraService cameras, PlayerAnimationConfiguration animationConfiguration) {
            _cameras = cameras;
            _animationConfiguration = animationConfiguration;
            _cameraCarryTurnModel = cameraCarryTurnModel;
            _landingConfiguration = landingConfiguration;
        }

        private void Awake() {
            _channel = _movable.GetComponent<BodyStateChannel>();
            _parts = new RagdollBodyParts(_ragdoll);
            _movableBody = new RagdollMovableBody(_ragdoll, _parts.Ground, _parts.Ride);
            _slipperyLimbs = new SlipperyLimbs(_ragdoll);
            _capsuleColliders = new CapsuleColliders(_capsule.transform, _ragdoll.transform);
            _modelRenderers = _ragdoll.GetComponentsInChildren<Renderer>(true);
            // The skins recompute their bounds from the bones every frame: the imported bind-pose bounds sit around the
            // hips, so an arm raised into a first-person view looking up (or a limb flung far off) was culled whole.
            foreach (Renderer modelRenderer in _modelRenderers)
                if (modelRenderer is SkinnedMeshRenderer skin)
                    skin.updateWhenOffscreen = true;
            Transform ragdollTransform = _ragdoll.transform;
            _home = ragdollTransform.parent;
            _homeLocalPosition = ragdollTransform.localPosition;
            _homeLocalRotation = ragdollTransform.localRotation;
            _homeLocalScale = ragdollTransform.localScale;
            _restOffsetLength = (_capsule.position - _ragdoll.Root.Rigidbody.position).magnitude;
            _parts.SetRunning(false);
            _ragdoll.SetKinematic(true);
            _ragdoll.SetCollisions(false);
            _ragdoll.SetInterpolation(false);
        }

        // A player object that is turned off (not destroyed) must not leave its ragdoll standing in the world.
        private void OnEnable() {
            if (_channel != null)
                _channel.OnShifted += OnWorldShifted;
            if (_isAwake && _ragdoll != null)
                _ragdoll.gameObject.SetActive(true);
        }

        private void OnDisable() {
            if (_channel != null)
                _channel.OnShifted -= OnWorldShifted;
            if (_isAwake && _ragdoll != null)
                _ragdoll.gameObject.SetActive(false);
        }

        private void OnDestroy() {
            _slipperyLimbs?.Dispose();
            // Awake, the ragdoll lives outside the player and would stay behind.
            if (_isAwake && _ragdoll != null)
                Destroy(_ragdoll.gameObject);
        }

        // A suspended body (a dead player) sleeps inside the capsule and is not drawn. It falls asleep at once, so the
        // caller can set up the capsule (colliders, freezing) right after without the sleep undoing it.
        public void SetSuspended(bool isSuspended) {
            _isSuspended = isSuspended;
            if (_copyDriver != null)
                _copyDriver.IsSuspended = isSuspended;
            if (isSuspended && _isAwake && _ragdoll != null)
                FallAsleep();
            foreach (Renderer modelRenderer in _modelRenderers)
                if (modelRenderer != null)
                    modelRenderer.enabled = isSuspended == false;
        }

        // A fainted player, or a dead one who comes back soon: the body stays in sight, limp, and flies or falls on by
        // itself until GetUp or GetUpAnew. False when there is no awake ragdoll here to go limp.
        public bool TryGoLimp() {
            if (_isAwake == false || _ragdoll == null || _parts.Knockdown == null)
                return false;

            _parts.Knockdown.KnockDown(LimpUntilGetUpSeconds);
            return true;
        }

        // The limp body comes to where it is: its control grows back.
        public void GetUp() {
            if (_isAwake && _ragdoll != null && _parts.Knockdown != null)
                _parts.Knockdown.GetUp();
        }

        // The limp body is back on its feet at once where the capsule is: it falls asleep, which straightens it, and
        // wakes up by itself in the next frame.
        public void GetUpAnew() {
            if (_isAwake && _ragdoll != null)
                FallAsleep();
        }

        private void Update() {
            if (_isAwake && _ragdoll == null)
                LoseRagdoll();

            bool simulated = _movable.SimulatesSelf || (_copyDriver != null && _copyDriver.IsSimulating);
            bool wanted = simulated && _isSuspended == false && _ragdoll != null;
            if (wanted != _isAwake) {
                if (wanted)
                    WakeUp();
                else
                    FallAsleep();
            }

            if (_isAwake)
                DrivePose();
            TurnCameraWithCarrier();
        }

        // The local player's view turns with the carrier the ragdoll rides, as the carrier is drawn each frame. A held
        // player's capsule is turned by its ride, and the view with it, so nothing is added then.
        private void TurnCameraWithCarrier() {
            ICarrier carrier = _isAwake && _movable.IsHeld == false ? LiveCarrier() : null;
            if (carrier == null || _movable.isLocalPlayer == false || _cameraCarryTurnModel == null) {
                _hasDrawnYaw = false;
                return;
            }

            float yaw = carrier.DrawnRotation.eulerAngles.y;
            if (_hasDrawnYaw)
                _cameraCarryTurnModel.AddTurn(Mathf.DeltaAngle(_lastDrawnYaw, yaw));

            _lastDrawnYaw = yaw;
            _hasDrawnYaw = true;
        }

        private void FixedUpdate() {
            if (_isAwake == false)
                return;

            if (_ragdoll == null) {
                LoseRagdoll();
                return;
            }

            _capsuleColliders.KeepOff();
            // A seat or a ride holds the player: the ragdoll is put on the seat's spot once, at rest on what the seat
            // stands on, then stands there carried by it like anyone on the deck (it does not walk while held), gently
            // pulled back so it never drifts off. It rides the seat's carrier for the whole hold, even with nothing under
            // its feet; with no floor under it, it is held up at the spot's height; far off, it is put back at once.
            if (_movable.IsHeld) {
                _parts.Ride.HoldOn(LiveHeldCarrier());
                if (_wasHeld == false)
                    StepOntoHeldSpot();
                else
                    PullTowardHeldSpot();
                _wasHeld = true;
                return;
            }

            if (_wasHeld) {
                LogSplit($"released from hold: capsule {_capsule.position} root {_ragdoll.Root.Rigidbody.position}");
                _lastPlacedCapsule = _capsule.position;
            }
            _wasHeld = false;
            // Feet planted on something that flies (the yellow plane): it carries the body.
            _parts.Ride.HoldOn(_movable.SurfaceStance.Carrier);

            FollowCapsuleTeleport();
            // Others may turn the capsule dynamic again; while the ragdoll leads it only follows.
            _capsule.isKinematic = true;
            _lastPlacedCapsule = CarriedRootPosition() + _capsuleOffset;
            _capsule.MovePosition(_lastPlacedCapsule);
            ReportSplit();
        }

        // Temporary [BodySplit] diagnostics: a wake-time offset far from the rest one keeps the capsule (the camera)
        // apart from the visible body until the next sleep. Reported at most every two seconds while it lasts.
        private void ReportSplit() {
            float extra = Mathf.Abs(_capsuleOffset.magnitude - _restOffsetLength);
            if (extra < 0.5f || Time.unscaledTime < _nextSplitReportTime)
                return;

            _nextSplitReportTime = Time.unscaledTime + 2f;
            LogSplit($"SPLIT capsule-root offset {_capsuleOffset} (len {_capsuleOffset.magnitude:F2}, rest {_restOffsetLength:F2})"
                     + $" capsule {_capsule.position} root {_ragdoll.Root.Rigidbody.position} knockedDown {_movable.IsKnockedDown}");
        }

        private void LogSplit(string message) {
            string role = _movable.isLocalPlayer ? "owner" : "copy";
            Debug.Log($"[BodySplit] {name} net {_movable.netId} {role} f{Time.frameCount} t{Time.unscaledTime:F2}: {message}", this);
        }

        // Where the carrier takes the root limb in this step. The ragdoll is carried by its velocity, so it gets there
        // only in the physics step that also moves the capsule: following where the ragdoll is before that step, the
        // capsule, and the camera on it, would trail it by a whole step of the carrier's way.
        private Vector3 CarriedRootPosition() {
            Vector3 root = _ragdoll.Root.Rigidbody.position;
            ICarrier carrier = LiveCarrier();
            return carrier != null ? CarrierMotion.CarryPoint(carrier.PoseBefore, carrier.PoseNow, root) : root;
        }

        // What the ragdoll rides. A carrier destroyed under the ride (the ship's scene unloaded when the crew goes back
        // to the lobby) counts as none: through the interface a destroyed object is not null.
        private ICarrier LiveCarrier() {
            ICarrier carrier = _parts.Ride != null ? _parts.Ride.Carrier : null;
            return carrier is Object carrierObject && carrierObject == null ? null : carrier;
        }

        // The seat places the capsule once a frame on the carrier as drawn, the ragdoll is carried once a physics step:
        // the spot is read in the drawn pose and put in the step's pose the ragdoll stands in now. Horizontally always;
        // vertically only up, out of a fall below the spot: otherwise the ragdoll stands at its own height (no
        // sitting). It stops at rest on the seat's carrier, so the carrier takes it along from this step.
        private void StepOntoHeldSpot() {
            Vector3 offset = HeldSpotOffset(out ICarrier carrier, out Vector3 up, out float sunk);
            if (sunk > 0f)
                offset += up * sunk;
            _ragdoll.MoveAllBy(offset);
            PutAtRestOn(carrier);
        }

        // Every limb moves with the carrier (or stands still on still ground), its spin stopped.
        private void PutAtRestOn(ICarrier carrier) {
            _ragdoll.StopAllMotion();
            if (carrier == null)
                return;

            foreach (RagdollLimb limb in _ragdoll.Limbs) {
                Rigidbody limbBody = limb.Rigidbody;
                if (limbBody.isKinematic == false)
                    limbBody.linearVelocity = CarrierMotion.PointVelocity(carrier.PoseBefore, carrier.PoseNow,
                        limbBody.position, Time.fixedDeltaTime);
            }
        }

        // A soft spring with damping toward the held spot, in the carrier's plane, as a push for this step: the body
        // may sway a little but keeps coming back. Its speed is taken relative to the carrier it rides. Sunk below the
        // spot with nothing under its feet, it is held up like on a floor (gravity cancelled, a spring and damping
        // upward). Too far from the spot it is put back at once.
        private void PullTowardHeldSpot() {
            RagdollStandSettings settings = _ragdoll.Profile.Stand;
            Vector3 offset = HeldSpotOffset(out ICarrier carrier, out Vector3 up, out float sunk);
            if (offset.magnitude > settings.HeldSpotSnapDistance || sunk > settings.HeldSpotSnapDistance) {
                LogSplit($"held body put back on its spot: off {offset.magnitude:F2} m, sunk {sunk:F2} m");
                StepOntoHeldSpot();
                return;
            }

            Vector3 velocity = _ragdoll.AverageVelocity;
            if (carrier != null)
                velocity -= CarrierMotion.PointVelocity(carrier.PoseBefore, carrier.PoseNow,
                    _ragdoll.Root.Rigidbody.position, Time.fixedDeltaTime);
            Vector3 planarVelocity = Vector3.ProjectOnPlane(velocity, up);

            Vector3 pull = offset.magnitude > settings.HeldSpotTolerance
                ? offset * settings.HeldSpotSpring
                : Vector3.zero;
            Vector3 acceleration = pull - planarVelocity * settings.HeldSpotDamping;
            if (sunk > settings.HeldFloorTolerance && _parts.Ground.IsGrounded == false) {
                float lift = Physics.gravity.magnitude + (sunk - settings.HeldFloorTolerance) * settings.HeldFloorSpring;
                acceleration += up * (lift - Vector3.Dot(velocity, up) * settings.HeldFloorDamping);
            }

            _ragdoll.AddAccelerationToAll(acceleration);
        }

        // From the root limb to the held spot, in the carrier's plane, and how far the root limb is below the spot
        // (negative above it). The seat places the capsule once a frame on the carrier as drawn, while the ragdoll is
        // carried once a physics step: the spot is read in the drawn pose and put in the step's pose the ragdoll stands
        // in now. A seated body may stand higher than the spot (a seat's capsule sits lower than a standing one): that
        // is left alone, only a body below it has lost its floor.
        private Vector3 HeldSpotOffset(out ICarrier carrier, out Vector3 up, out float sunk) {
            Vector3 spot = _capsule.position - _capsuleOffset;
            up = Vector3.up;
            carrier = LiveHeldCarrier() ?? LiveCarrier();
            if (carrier != null) {
                Pose drawn = new(carrier.DrawnPosition, carrier.DrawnRotation);
                spot = CarrierMotion.ToWorldPoint(carrier.PoseBefore, CarrierMotion.ToLocalPoint(drawn, spot));
                up = carrier.PoseBefore.rotation * Vector3.up;
            }

            Vector3 toSpot = spot - _ragdoll.Root.Rigidbody.position;
            sunk = Vector3.Dot(toSpot, up);
            return Vector3.ProjectOnPlane(toSpot, up);
        }

        // What the seat holding the player stands on. A carrier destroyed under the hold counts as none.
        private ICarrier LiveHeldCarrier() {
            ICarrier carrier = _movable.HeldCarrier;
            return carrier is Object carrierObject && carrierObject == null ? null : carrier;
        }

        // Held, or let go since the last step, the capsule's place is taken as it is, so its jump would be missed (a
        // landing lets the seated players go and shifts the world in one frame): the ragdoll goes along right here.
        // Otherwise the next step sees the capsule's jump (FollowCapsuleTeleport).
        private void OnWorldShifted(Vector3 delta) {
            LogSplit($"world shift {delta} awake {_isAwake} wasHeld {_wasHeld}");
            if (_isAwake && _wasHeld && _ragdoll != null)
                _ragdoll.MoveAllBy(delta);
        }

        private void FollowCapsuleTeleport() {
            Vector3 moved = _capsule.position - _lastPlacedCapsule;
            if (moved.sqrMagnitude <= TeleportDistance * TeleportDistance)
                return;

            LogSplit($"ragdoll follows capsule jump {moved} (len {moved.magnitude:F2})");
            _ragdoll.MoveAllBy(moved);
            _ragdoll.StopAllMotion();
        }

        // A scene root of its own now: it goes where the players live, so a map unload does not take it.
        private static void MoveToPersistentScene(GameObject ragdoll) {
            Scene persistent = SceneManager.GetSceneByName(SceneNames.Global);
            if (persistent.IsValid() && persistent.isLoaded)
                SceneManager.MoveGameObjectToScene(ragdoll, persistent);
            else
                DontDestroyOnLoad(ragdoll);
        }

        // The ragdoll was destroyed under a live player (it should not be): the capsule takes over again for good.
        private void LoseRagdoll() {
            _movable.SetDrivenBody(null);
            _capsuleColliders.Restore();
            _capsule.isKinematic = false;
            _floatingController.HoverEnabled = true;
            _isAwake = false;
            Debug.LogWarning($"Ragdoll: the body of {name} was lost; it walks as a capsule now.", this);
        }

        private void WakeUp() {
            Vector3 velocity = _capsule.isKinematic ? Vector3.zero : _capsule.linearVelocity;
            // A look still sliding after its body would be taken for the capsule's place on the ragdoll and stay for good.
            if (_copyDriver != null)
                _copyDriver.DropVisualLag();
            // Put somewhere else in this very frame (a revive), the capsule took the sleeping limbs along only as
            // transforms: their rigidbodies still are at the old place, and the offset would keep the whole way between.
            Physics.SyncTransforms();
            _capsuleOffset = _capsule.position - _ragdoll.Root.Rigidbody.position;
            LogSplit($"wake: offset {_capsuleOffset} (len {_capsuleOffset.magnitude:F2}, rest {_restOffsetLength:F2})"
                     + $" capsule {_capsule.position} held {_movable.IsHeld} capsuleKinematic {_capsule.isKinematic}");

            _parts.Animator.enabled = true;
            _ragdoll.transform.SetParent(null, true);
            MoveToPersistentScene(_ragdoll.gameObject);
            _lastPlacedCapsule = _capsule.position;
            _wasHeld = false;
            _ragdoll.SetInterpolation(true);
            _ragdoll.SetKinematic(false);
            _ragdoll.SetCollisions(true);
            _ragdoll.StopAllMotion();
            _ragdoll.AddVelocityChangeToAll(velocity);
            _parts.SetRunning(true);
            _parts.Sampler.TakeOver();
            _parts.HandLocomotionToOwner();

            _capsuleColliders.TurnOff();
            if (_movable.IsHeld == false)
                _capsule.isKinematic = true;
            _floatingController.HoverEnabled = false;
            _movable.SetDrivenBody(_movableBody);
            _isAwake = true;
        }

        private void FallAsleep() {
            Vector3 velocity = _ragdoll.AverageVelocity;
            _movable.SetDrivenBody(null);
            _slipperyLimbs.Set(false);
            _parts.Ride.HoldOn(null);
            _headFirstTurn.Reset();
            _parts.Sampler.Tilt = Quaternion.identity;
            _parts.SetRunning(false);
            _ragdoll.SetKinematic(true);
            _ragdoll.SetCollisions(false);
            _ragdoll.SetInterpolation(false);

            Transform ragdollTransform = _ragdoll.transform;
            ragdollTransform.SetParent(_home, false);
            ragdollTransform.localPosition = _homeLocalPosition;
            ragdollTransform.localRotation = _homeLocalRotation;
            ragdollTransform.localScale = _homeLocalScale;
            bool animatorActive = _parts.Animator.isActiveAndEnabled;
            _parts.ResetPose();
            LogSplit($"sleep: animatorActive {animatorActive} suspended {_isSuspended} held {_movable.IsHeld}"
                     + $" root-to-capsule after reset {(_capsule.position - _ragdoll.Root.Rigidbody.position).magnitude:F2}"
                     + $" (rest {_restOffsetLength:F2})");

            _capsuleColliders.Restore();
            _isAwake = false;
            // A ride or a seat keeps holding the capsule; only a free capsule walks on by itself.
            if (_movable.IsHeld)
                return;

            _capsule.isKinematic = false;
            _capsule.linearVelocity = velocity;
            _floatingController.HoverEnabled = true;
        }

        // How the pose is turned: toward the shown look, and head first while drifting. The animator's parameters are
        // PlayerAnimationModule's (PlayerAnimationDriver).
        private void DrivePose() {
            FloorLanding landing = _movable.FloorLanding;
            // The injected parts come after Awake, so it is made here.
            _standingTurn ??= new StandingBodyTurn(_movable, _parts.Ground, _cameras, _animationConfiguration);
            float standingYaw = _standingTurn.Step(_movable.ShownLookYaw, Time.deltaTime);
            SurfaceStance stance = _movable.SurfaceStance;
            bool isRockFlip = stance.IsActive && stance.Landing.IsFlipping;
            bool isFlyingFree = (_movable.IsDrifting && landing.IsActive == false) || stance.IsActive;
            if (_movable.PlatformDive.IsActive && _movable.PlatformDive.FacingYaw.HasValue)
                _diveFacing.Face(_movable.PlatformDive.FacingYaw.Value);
            float flyingYaw = _diveFacing.Step(_movable.PlatformDive.IsActive || isRockFlip, isFlyingFree, _shownYaw, standingYaw,
                _animationConfiguration.Dive.OutTurnPerSecond, Time.deltaTime);
            float yaw = landing.FacingYaw ?? flyingYaw;
            if (isRockFlip && _isRockFlip == false)
                _flipTurn.Begin(Quaternion.Inverse(stance.Tilt) * _parts.Sampler.Tilt, _shownYaw, yaw,
                    _landingConfiguration.RockFlipMinDegrees,
                    _landingConfiguration.RockFlipMaxDegreesPerSecond * stance.Landing.FlipSeconds);
            else if (landing.IsFlipping && _isShowingFlip == false)
                _flipTurn.Begin(_parts.Sampler.Tilt, _shownYaw, yaw);

            _isRockFlip = isRockFlip;
            _isShowingFlip = landing.IsFlipping || isRockFlip;
            _parts.Follower.TurnsWhole = _isShowingFlip || stance.IsHopping || _movable.PlatformDive.IsActive || IsTurningInFlight();
            _slipperyLimbs.Set(landing.IsSlidingIn || landing.IsSliding || landing.IsRunningOut);
            _shownYaw = yaw;
            _parts.Sampler.FacingYaw = yaw;
            _parts.Drag.IsHeldStanding = _movable.IsHeld || _movable.SurfaceStance.IsStanding;
            TurnHeadFirstWhileDrifting();
        }

        // One flight pose goes over into another: the springs alone would swing past it.
        private bool IsTurningInFlight() =>
            _parts.Sampler.IsSmoothing && (_movable.IsDrifting || _movable.IsLaunched) && _movable.SurfaceStance.IsStanding == false;

        // From the flight's tilt to the surface's, then exactly with it.
        private Quaternion TurnToStance(Quaternion shown, SurfaceStance stance) {
            const float caughtUpDegrees = 2f;
            _isOnStance |= Quaternion.Angle(shown, stance.Tilt) < caughtUpDegrees;
            if (_isOnStance)
                return stance.Tilt;

            float share = 1f - Mathf.Exp(-Time.deltaTime / Mathf.Max(stance.PoseTurnSeconds, 0.0001f));
            return Quaternion.Slerp(shown, stance.Tilt, share);
        }

        // The dive's clip turns the body over by itself and ends head first; the drift goes on from the usual head first turn,
        // and the pose's smoothing goes over between the two.
        private void TurnThroughDive() {
            const float atOncePerSecond = 1000f;
            _parts.Sampler.Tilt = _movable.PlatformDive.Tilt;
            _headFirstTurn.Step(_drift.IsDrifting, _ragdoll.AverageVelocity, _drift.Settings, atOncePerSecond, Time.deltaTime);
        }

        // A drifting body turns smoothly to fly head first; caught by a carrier, coming down on a floor (quickly, or
        // over in a somersault: FloorLanding) or back on its feet it stands upright again. Each peer shows it on its own from the body's velocity. A body landing or standing on a rock's side turns
        // to the stance's tilt instead, and flies on from it.
        private void TurnHeadFirstWhileDrifting() {
            SurfaceStance stance = _movable.SurfaceStance;
            if (_isRockFlip) {
                _isOnStance = false;
                _parts.Sampler.Tilt = stance.Tilt * _flipTurn.Rotation(stance.Landing.FlipShare, stance.Landing.IsTurnedByClip);
                _headFirstTurn.Hold(_parts.Sampler.Tilt);
                return;
            }

            if (stance.IsHopping) {
                _isOnStance = false;
                _parts.Sampler.Tilt = _hopTurn.Tilt(_parts.Sampler.Tilt, stance.Tilt,
                    Quaternion.Euler(0f, _parts.Sampler.ShownFacingYaw, 0f), stance.Landing);
                _headFirstTurn.Hold(_parts.Sampler.Tilt);
                return;
            }

            if (stance.IsActive && stance.IsFlyingIn == false) {
                _parts.Sampler.Tilt = TurnToStance(_parts.Sampler.Tilt, stance);
                _headFirstTurn.Hold(_parts.Sampler.Tilt);
                return;
            }

            _isOnStance = false;
            if (_isShowingFlip) {
                _parts.Sampler.Tilt = _flipTurn.Rotation(_movable.FloorLanding.FlipShare,
                    _movable.FloorLanding.IsTurnedByClip);
                _headFirstTurn.Hold(_parts.Sampler.Tilt);
                return;
            }

            if (_movable.PlatformDive.IsActive) {
                TurnThroughDive();
                return;
            }

            if (_movable.FloorLanding.IsActive && _drift.Settings != null) {
                _parts.Sampler.Tilt = _headFirstTurn.Step(false, Vector3.zero, _drift.Settings,
                    1f / _landingConfiguration.TurnSeconds, Time.deltaTime);
                return;
            }

            bool isFlying = _drift.IsDrifting && (_parts.Ride == null || _parts.Ride.Carrier == null);
            // A flight to a rock's side is over in about a second: the body goes head first as fast as it flips to land.
            _parts.Sampler.Tilt = stance.IsFlyingIn && _drift.Settings != null
                ? _headFirstTurn.Step(isFlying, _ragdoll.AverageVelocity, _drift.Settings,
                    Mathf.Max(1f / Mathf.Max(stance.PoseTurnSeconds, 0.01f), _drift.Settings.HeadFirstTurnPerSecond), Time.deltaTime)
                : _headFirstTurn.Step(isFlying, _ragdoll.AverageVelocity + _drift.KeysTurnFlight, _drift.Settings, Time.deltaTime);
        }
    }
}
