using Features.PlayerAnimationModule;
using Features.PlayerAnimationModule.Reach;
using Features.WeaponModule.Scripts.Feel;
using Features.WeaponModule.Scripts.Parts.Holding;
using UnityEngine;

namespace Features.HandWeaponModule.Scripts {
    // The player's real right hand as the place a hand weapon sits, on every peer that simulates the body. While a
    // weapon is held the arm reaches along the aim (pitched by a melee weapon's swing, so a blow swings the whole arm) (a LimbReach request below an attack's, so a slap still takes the
    // hand): the palm goes to where the weapon's grip is for its current roll (HandWeaponPose.RolledGrip), the hand
    // turned to hold it, and the weapon is placed with its grip in the palm (GripPoint). The same pose on every peer
    // and in both views, since it is the body's own hand. The hand is clenched into a fist on the weapon (RightFistLayer).
    // Sets the hand's goal before the ragdoll samples its pose (AnimatedPoseSampler, -95), so the arm follows it the same
    // physics step.
    [DefaultExecutionOrder(-96)]
    public sealed class HandWeaponGrip : MonoBehaviour {
        // An attack (the slap, priority 0 and newer) wins the hand over the weapon.
        private const int REACH_PRIORITY = -1;

        [SerializeField] private LimbReach _reach;
        [Tooltip("Clenches the right hand into a fist while a weapon is held.")]
        [SerializeField] private RightFistLayer _fist;
        [Tooltip("Plays a melee weapon's blows as the body's animation; the arm follows the animation during a blow.")]
        [SerializeField] private PlayerAnimationDriver _animation;
        [SerializeField] private Transform _upperArm;
        [SerializeField] private Transform _lowerArm;
        [SerializeField] private Transform _hand;
        [Tooltip("A bone toward the fingers (the middle finger's first bone): the palm lies between it and the wrist.")]
        [SerializeField] private Transform _fingers;
        [Tooltip("Where the palm is between the wrist (0) and the finger bone (1).")]
        [SerializeField, Range(0f, 1f)] private float _palmShare = 0.5f;
        [Tooltip("How far the hand reaches along the aim from the shoulder, as a share of the arm's length (1: straight).")]
        [SerializeField, Range(0.3f, 1f)] private float _reachShare = 0.85f;
        [Tooltip("Where the palm faces on the weapon, in the weapon's frame (z: the barrel, y: up): the right hand on the grip's right side faces left. The hand bone's forward axis is the palm's normal.")]
        [SerializeField] private Vector3 _palmFacingOnWeapon = Vector3.left;
        [Tooltip("Where the fingers point on the weapon, in the weapon's frame (z: the barrel, y: up). The hand bone's up axis points along the fingers.")]
        [SerializeField] private Vector3 _fingersAlongWeapon = Vector3.forward;

        private readonly HandWeaponPose _pose = new HandWeaponPose();

        private LimbReachRequest _request;
        private IWeaponAim _aim;
        private IWeaponArmSwing _armSwing;
        private int _shownBlows;
        private int _shownLandings;
        private Vector3 _gripOffset;
        private Vector3 _muzzleOffset;
        private float _armLength;
        private Vector3 _palmInHand;

        public Vector3 GripPoint => Vector3.Lerp(_hand.position, _fingers.position, _palmShare);
        // How the body's pose stands (tilted head first while drifting): the weapon rolls with it.
        public Quaternion BodyRotation => _reach.Sampler.ShownRotation;
        // The weapon turned as the real hand holds it: it turns with the hand at once, wherever physics has the hand.
        public Quaternion HeldWeaponRotation => _hand.rotation * Quaternion.Inverse(HandOnWeapon);
        // How far round its barrel the held weapon is turned now (HandWeaponPoseDriver eases it).
        public float RollDegrees { get; set; }
        // Where the arm reaches now: the aim, pitched by a melee weapon's swing.
        public Vector3 ReachDirection => _aim == null ? Vector3.zero
            : _armSwing == null ? _aim.Direction
            : _pose.Pitched(_aim.Direction, _armSwing.ArmPitchDegrees);
        public bool IsValid => _reach != null && _upperArm != null && _lowerArm != null && _hand != null && _fingers != null;

        // The hand's turn in the weapon's frame.
        private Quaternion HandOnWeapon => Quaternion.LookRotation(_palmFacingOnWeapon, _fingersAlongWeapon);

        private void Awake() {
            if (IsValid == false)
                return;

            _armLength = Vector3.Distance(_upperArm.position, _lowerArm.position) + Vector3.Distance(_lowerArm.position, _hand.position);
            _palmInHand = Quaternion.Inverse(_hand.rotation) * (GripPoint - _hand.position);
        }

        private void OnDisable() =>
            End();

        public void Begin(IWeaponAim aim, IWeaponArmSwing armSwing, Vector3 gripOffset, Vector3 muzzleOffset) {
            End();
            _aim = aim;
            _armSwing = armSwing;
            _gripOffset = gripOffset;
            _muzzleOffset = muzzleOffset;
            RollDegrees = 0f;
            _shownBlows = (armSwing as IMeleeBlowSource)?.BlowCount ?? 0;
            _shownLandings = (armSwing as IMeleeBlowSource)?.LandedCount ?? 0;
            if (IsValid)
                _request = _reach.Request(LimbId.RightHand, REACH_PRIORITY);
            if (_fist != null)
                _fist.IsClenched = true;
        }

        public void End() {
            _request?.Release();
            _request = null;
            _aim = null;
            _armSwing = null;
            if (_fist != null)
                _fist.IsClenched = false;
        }

        // Runs before the ragdoll samples its pose (LimbReach reads the goal on that sample).
        private void FixedUpdate() {
            if (_request == null)
                return;

            Vector3 direction = ReachDirection;
            if (direction.sqrMagnitude < 1e-6f) {
                _request.Weight = 0f;
                return;
            }

            if (PlaysBlow(_aim.Direction)) {
                _request.Weight = 0f;
                return;
            }

            _request.Weight = 1f;
            float reachScale = _armSwing?.ArmReachScale ?? 1f;
            Vector3 uprightGrip = _upperArm.position + direction.normalized * (_armLength * _reachShare * reachScale);
            Vector3 grip = _pose.RolledGrip(uprightGrip, direction, _gripOffset, _muzzleOffset, RollDegrees);
            Quaternion weapon = _pose.Rotation(direction, RollDegrees);
            // A melee blow turns the hand in the wrist round the palm; the weapon, held as the hand holds it, turns too.
            float wristPitch = _armSwing?.WristPitchDegrees ?? 0f;
            Quaternion hand = Quaternion.AngleAxis(wristPitch, weapon * Vector3.right) * weapon * HandOnWeapon;
            _request.SetGoal(grip - hand * _palmInHand, hand);
        }

        // A melee weapon's blow plays as the body's animation, aimed where the holder looks; the hand lets the
        // animation have the arm until the blow is over. False for any other weapon, or between blows.
        private bool PlaysBlow(Vector3 aim) {
            if (_animation == null || _armSwing is not IMeleeBlowSource blow)
                return false;

            _animation.SetFloat(PlayerAnimatorParameters.SwingAim, MeleeArmElevation(aim));
            if (blow.BlowCount != _shownBlows) {
                _shownBlows = blow.BlowCount;
                _animation.Play(PlayerAnimatorParameters.MeleeSwing);
            }

            if (blow.LandedCount != _shownLandings) {
                _shownLandings = blow.LandedCount;
                _animation.HoldPose(blow.HitStopSeconds);
            }

            return blow.IsBlowing;
        }

        private static float MeleeArmElevation(Vector3 aim) =>
            Mathf.Atan2(aim.y, new Vector2(aim.x, aim.z).magnitude) * Mathf.Rad2Deg;
    }
}
