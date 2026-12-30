using Features.WeaponModule.Scripts.Definitions;
using Features.WeaponModule.Scripts.Parts.Delivery;
using UnityEngine;

namespace Features.WeaponModule.Scripts.Feel {
    // How an orb thrown by hand (the binding bomb, the black hole) looks on one peer: the arm swings it off, the orb in
    // the hand is gone and grows back while the cooldown runs. It is no gun: no muzzle flash, recoil, tracer or shake.
    // The orb grows by the clock, held or put away (Update), so it is ready when the weapon is.
    public sealed class ThrownOrbFeel : MonoBehaviour, IWeaponFeelPresenter, IWeaponArmSwing {
        [Tooltip("Where the orb leaves the hand: its middle.")]
        [SerializeField] private Transform _muzzle;
        [Tooltip("The orb in the hand; it is scaled from nothing to its own size.")]
        [SerializeField] private Transform _orb;
        [Tooltip("The weapon it belongs to: its cooldown is how long the orb grows back.")]
        [SerializeField] private WeaponDefinition _weapon;
        [Tooltip("How fast the orb pops to its full size once it is ready, seconds.")]
        [SerializeField, Min(0f)] private float _popSeconds = 0.2f;
        [Header("Throw")]
        [Tooltip("The arm's pitch below the aim at rest, degrees.")]
        [SerializeField] private float _restArmDegrees = 25f;
        [SerializeField, Min(0f)] private float _windUpSeconds = 0.05f;
        [SerializeField, Min(0f)] private float _throwSeconds = 0.1f;
        [Tooltip("How long the arm stays out after the throw, seconds: the ragdoll arm lags.")]
        [SerializeField, Min(0f)] private float _holdSeconds = 0.12f;
        [SerializeField, Min(0f)] private float _recoverSeconds = 0.35f;
        [Tooltip("Degrees the arm goes up off its rest on the wind-up (negative raises it).")]
        [SerializeField] private float _windUpDegrees = -60f;
        [Tooltip("Degrees the arm comes down below its rest at the end of the throw.")]
        [SerializeField] private float _throwDegrees = 25f;
        [Tooltip("How far the elbow bends at the full wind-up, as a share of the arm's reach.")]
        [SerializeField, Range(0f, 0.9f)] private float _windUpBend = 0.4f;
        [Tooltip("How far the arm straightens at the end of the throw, as a share of its reach.")]
        [SerializeField, Range(0f, 0.5f)] private float _throwExtend = 0.15f;

        private MeleeSwing _swing;
        private Vector3 _fullScale;
        private float _thrownAt = float.NegativeInfinity;

        public Transform Muzzle => _muzzle;
        public float ArmPitchDegrees => _restArmDegrees + (_swing?.Angle ?? 0f);
        public float ArmReachScale => _swing?.ReachScale(_windUpBend, _throwExtend) ?? 1f;
        public float WristPitchDegrees => 0f;

        private void Awake() =>
            _fullScale = _orb.localScale;

        private void Update() =>
            _orb.localScale = _fullScale * ThrownOrbCharge.SizeAt(Time.time - _thrownAt, 1f / _weapon.ShotsPerSecond, _popSeconds);

        public void Bind(WeaponFeelProfile profile, IWeaponFeelFloor floor) =>
            _swing = new MeleeSwing(_windUpSeconds, _throwSeconds, _holdSeconds, _recoverSeconds, _windUpDegrees, _throwDegrees);

        public void SetViewOwned(bool isViewOwned) {
        }

        public void PresentFiring(bool isFiring, float readiness) {
        }

        public void PresentShot(in WeaponShotOutcome outcome) {
            _thrownAt = Time.time;
            _orb.localScale = Vector3.zero;
            _swing.Start();
        }

        public void Advance(float deltaTime) =>
            _swing.Advance(deltaTime);
    }
}
