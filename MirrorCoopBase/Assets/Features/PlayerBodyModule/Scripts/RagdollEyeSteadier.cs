using Features.ActiveRagdollModule;
using Features.CharacterMovableModule.Scripts;
using Features.FloatingControllerModule;
using UnityEngine;

namespace Features.PlayerBodyModule {
    // Keeps the camera eye steady on a walking ragdoll. The capsule (and the eye on it) follows the root limb, which
    // sways and bounces whenever the limbs move hard (a hammer blow): the arm's push sends the hips forward and back
    // around the body's still centre of mass, and the hover springs the whole body up and down. Like a head that holds
    // its gaze, the eye takes its horizontal place from the centre of mass (plus the eye's slow, steady offset from it) and its
    // height through a smoothing while the body stands; in the air and for a moment after landing (the landing sag)
    // it follows the body at once. Heights are smoothed
    // in the frame of the carrier stood on, so a moving deck never leaves the view behind. A held, knocked-down or
    // sleeping body gets no correction. A weightless body (drifting in open space) carries its eye over its centre of
    // mass on a leash instead. A body standing on a rock's side (the movement's SurfaceStance) carries its eye
    // turned with the stance's tilt round the hips, so the view sits at the head, and gets no correction either.
    public sealed class RagdollEyeSteadier : MonoBehaviour {
        [SerializeField] private Transform _eye;
        [SerializeField] private PlayerRagdollBody _body;
        [SerializeField] private RagdollBody _ragdoll;
        [SerializeField] private RagdollGroundSensor _ground;
        [SerializeField] private CharacterMovableBase _movable;

        [Tooltip("How slowly the eye's steady offset from the centre of mass is taken on, seconds. Faster sway of the " +
                 "hips than this does not reach the eye.")]
        [Min(0.01f)]
        [SerializeField] private float _offsetFollowSeconds = 0.6f;
        [Tooltip("Smoothing of the eye's height while the body stands, seconds: hides the hover's bounce, softens steps.")]
        [Min(0.01f)]
        [SerializeField] private float _standingHeightSeconds = 0.25f;
        [Tooltip("After landing the eye keeps following the body's height for this long, seconds, so the landing sag " +
                 "still shows; the smoothing starts after it.")]
        [Min(0f)]
        [SerializeField] private float _landingFollowSeconds = 0.5f;
        [Tooltip("The eye never moves farther than this off the body's own eye point, metres.")]
        [Min(0f)]
        [SerializeField] private float _maxCorrection = 0.3f;
        [Tooltip("How long the correction takes to come in or fade out when the body starts or stops leading, seconds.")]
        [Min(0.01f)]
        [SerializeField] private float _blendSeconds = 0.2f;

        [Header("Flying weightless")]
        [Tooltip("A drifting body's eye rides this far above the limbs' centre of mass, metres, whatever way the body lies.")]
        [SerializeField] private float _flightEyeHeight = 0.6f;
        [Tooltip("How fast the flying eye closes the gap to its place, per second.")]
        [Min(0f)]
        [SerializeField] private float _flightFollowPerSecond = 5f;
        [Tooltip("The flying eye is never farther than this from its place, metres.")]
        [Min(0f)]
        [SerializeField] private float _flightLeash = 0.1f;

        private Vector3 _restLocal;
        private Vector3 _flightEye;
        private bool _hasFlightEye;
        private float _flightWeight;
        private Vector3 _offset;
        private Vector3 _steady;
        private Vector3 _lastCentre;
        private object _frame;
        private Pose _lastFrame = Pose.identity;
        private bool _hasState;
        private float _weight;
        private float _standingSeconds;
        private readonly EyeGlide _glide = new();

        // How far the shown eye is from its place on the capsule. Whoever takes the body over needs it to keep the view still:
        // a held or sleeping body's eye is on its place at once.
        public Vector3 Shift => _eye.position - _eye.parent.TransformPoint(_restLocal);

        // The view goes on with this speed and eases back onto the body within the time.
        public void GlideOn(Vector3 velocity, float seconds) =>
            _glide.Begin(_eye.position, velocity, seconds, Time.time);

        // The player was put elsewhere at once: the view goes along.
        public void StopGlide() =>
            _glide.Stop();

        public void ShiftGlide(Vector3 delta) =>
            _glide.Shift(delta);

        private void Awake() =>
            _restLocal = _eye.localPosition;

        private void OnDisable() {
            _eye.localPosition = _restLocal;
            _glide.Stop();
            _hasState = false;
            _weight = 0f;
            _hasFlightEye = false;
            _flightWeight = 0f;
        }

        private void LateUpdate() {
            PlaceEye();
            _eye.position = _glide.Place(_eye.position, Time.time);
        }

        private void PlaceEye() {
            Vector3 restLocal = TiltedRestLocal();
            _eye.localPosition = restLocal;
            bool isFree = _body.IsAwake && _ragdoll != null && _ragdoll.Root != null && _movable.IsHeld == false
                          && IsTilted() == false;
            bool leads = isFree && _movable.IsKnockedDown == false;
            // A weightless body keeps its flying eye while it is knocked down too, so the view does not hop to the
            // capsule when the body goes limp and glide back when it wakes.
            bool flies = isFree && _movable.IsDrifting;
            float blendStep = Time.deltaTime / _blendSeconds;
            _weight = Mathf.MoveTowards(_weight, leads ? 1f : 0f, blendStep);
            _flightWeight = flies || leads ? Mathf.MoveTowards(_flightWeight, flies ? 1f : 0f, blendStep) : 0f;
            if (leads == false)
                _hasState = false;

            if (_flightWeight <= 0f)
                _hasFlightEye = false;

            if (leads == false && _flightWeight <= 0f)
                return;

            Vector3 raw = _eye.position;
            Vector3 standing = leads
                ? Vector3.ClampMagnitude(Steady(raw) - raw, _maxCorrection) * _weight
                : Vector3.zero;
            Vector3 flying = _flightWeight > 0f ? FlightEye(raw + standing) - raw : Vector3.zero;
            Vector3 correction = Vector3.Lerp(standing, flying, _flightWeight);
            _eye.localPosition = restLocal + _eye.parent.InverseTransformVector(correction);
        }

        // A weightless body's eye: over the limbs' drawn centre of mass, followed on a leash (EyeLeash). It does not
        // look at the capsule, which trails the body by a physics step (0.8 m at 40 m/s), nor at how the body lies.
        // It starts from where the eye was.
        private Vector3 FlightEye(Vector3 eyeNow) {
            Vector3 place = DrawnCentreOfMass() + Vector3.up * _flightEyeHeight;
            if (_hasFlightEye == false) {
                _flightEye = eyeNow;
                _hasFlightEye = true;
            }

            _flightEye = EyeLeash.Step(_flightEye, place, _flightFollowPerSecond, _flightLeash, Time.deltaTime);
            return _flightEye;
        }

        // The eye's rest place turned with the stance's tilt round the root limb (the hips), which the capsule follows
        // upright: turned round the capsule the eye ended up a metre past the head.
        private Vector3 TiltedRestLocal() {
            Transform parent = _eye.parent;
            if (parent == null || IsTilted() == false || _ragdoll == null || _ragdoll.Root == null)
                return _restLocal;

            Vector3 pivot = _ragdoll.Root.transform.position;
            Vector3 upright = parent.TransformPoint(_restLocal);
            return parent.InverseTransformPoint(pivot + _movable.SurfaceStance.Tilt * (upright - pivot));
        }

        private bool IsTilted() =>
            Quaternion.Angle(_movable.SurfaceStance.Tilt, Quaternion.identity) > 0.5f;

        private Vector3 Steady(Vector3 raw) {
            Vector3 centre = DrawnCentreOfMass();
            Quaternion facing = Facing();
            // The capsule is placed where the root limb was before the physics step, so it is drawn a step behind the
            // limbs: it only feeds the slow offset, never the fast part of the eye's place.
            Vector3 offset = Quaternion.Inverse(facing) * Vector3.ProjectOnPlane(raw - centre, Vector3.up);
            ICarrier carrier = LiveCarrier();
            Pose frame = carrier != null ? new Pose(carrier.DrawnPosition, carrier.DrawnRotation) : Pose.identity;
            Vector3 centreLocal = ToFrame(frame, centre);
            if (_hasState == false || ReferenceEquals(_frame, carrier) == false) {
                _offset = _hasState ? _offset : offset;
                _steady = _hasState ? ToFrame(frame, FromFrame(_lastFrame, _steady)) : ToFrame(frame, raw);
                _lastCentre = centreLocal;
                _frame = carrier;
                _hasState = true;
            }

            float dt = Time.deltaTime;
            _offset = Vector3.Lerp(_offset, offset, Share(dt, _offsetFollowSeconds));
            Vector3 level = centre + facing * _offset;
            Vector3 target = ToFrame(frame, new Vector3(level.x, raw.y, level.z));

            bool onGround = _ground != null && _ground.IsGrounded && _ground.CanStand;
            _standingSeconds = onGround ? _standingSeconds + dt : 0f;
            bool stands = onGround && _standingSeconds >= _landingFollowSeconds;
            float height = stands
                ? Mathf.Lerp(_steady.y, target.y, Share(dt, _standingHeightSeconds))
                : _steady.y + (centreLocal.y - _lastCentre.y);
            // In the air and while landing the eye moves with the body and only slowly settles onto its own eye point.
            if (stands == false)
                height = Mathf.Lerp(height, target.y, Share(dt, _standingHeightSeconds));
            _steady = new Vector3(target.x, height, target.z);
            _lastCentre = centreLocal;
            _lastFrame = frame;
            return FromFrame(frame, _steady);
        }

        // Mass-weighted middle of the limbs as drawn this frame (interpolated), so it moves in step with the capsule.
        private Vector3 DrawnCentreOfMass() {
            Vector3 sum = Vector3.zero;
            float mass = 0f;
            foreach (RagdollLimb limb in _ragdoll.Limbs) {
                float limbMass = limb.Rigidbody.mass;
                sum += limb.transform.TransformPoint(limb.Rigidbody.centerOfMass) * limbMass;
                mass += limbMass;
            }

            return mass > 0f ? sum / mass : _ragdoll.Root.transform.position;
        }

        // The body's shown look, so an offset held while turning turns with the body. Not the hips' own heading: a body
        // flying head first lies flat, its hips look down, and their heading along the ground flipped from side to side
        // with every small roll, throwing the eye across the body.
        private Quaternion Facing() =>
            Quaternion.Euler(0f, _movable.ShownLookYaw, 0f);

        // What the body stands on; a destroyed carrier counts as none (through the interface it is not null).
        private ICarrier LiveCarrier() {
            ICarrier carrier = _ground != null ? _ground.Carrier : null;
            return carrier is Object carrierObject && carrierObject == null ? null : carrier;
        }

        private static Vector3 ToFrame(Pose frame, Vector3 world) =>
            Quaternion.Inverse(frame.rotation) * (world - frame.position);

        private static Vector3 FromFrame(Pose frame, Vector3 local) =>
            frame.position + frame.rotation * local;

        private static float Share(float deltaTime, float seconds) =>
            1f - Mathf.Exp(-deltaTime / seconds);
    }
}
