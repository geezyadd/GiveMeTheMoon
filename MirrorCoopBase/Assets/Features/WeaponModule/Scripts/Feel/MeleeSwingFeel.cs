using Features.CameraModule.Contracts;
using Features.VfxModule;
using Features.WeaponModule.Scripts.Definitions;
using Features.WeaponModule.Scripts.Parts.Delivery;
using UnityEngine;
using Zenject;

namespace Features.WeaponModule.Scripts.Feel {
    // How a melee weapon in a hand (the hammer) looks and feels on one peer: every blow swings the holder's arm
    // (ArmPitchDegrees and ArmReachScale, read by the hand's grip: the elbow bends on the wind-up and straightens on the
    // strike) and turns the hand in the wrist (WristPitchDegrees), the weapon turning with the hand (wind-up, strike,
    // hold, return), and when the strike lands on something the profile's impact effect plays where
    // it struck and the holder's view gets a short kick. The blow itself was decided when it was pressed; the swing
    // only shows it, the impact waiting for the strike to land. The holder drives it every frame with Advance.
    public sealed class MeleeSwingFeel : MonoBehaviour, IWeaponFeelPresenter, IWeaponArmSwing, IMeleeBlowSource {
        [Tooltip("The point the blow is measured from, at the hand: it does not swing.")]
        [SerializeField] private Transform _muzzle;
        [Tooltip("The arm's pitch below the aim at rest, degrees: the hand holds the weapon low in front, as when looking down, and the swing goes from there.")]
        [SerializeField] private float _restArmDegrees = 40f;
        [Tooltip("The wrist's turn at rest, degrees: hand and weapon together rest tipped back (head up and back, ready), which keeps the wrist off its joint limit and free to turn in a blow (the upright rest grip pinned it at its 30 degree limit). The weapon sits in the hand as modelled.")]
        [SerializeField] private float _restWristDegrees = -45f;
        [SerializeField, Min(0f)] private float _windUpSeconds = 0.12f;
        [SerializeField, Min(0f)] private float _strikeSeconds = 0.09f;
        [Tooltip("How long the arm stays down after the strike before it lands and returns: the ragdoll arm lags.")]
        [SerializeField, Min(0f)] private float _holdSeconds = 0.1f;
        [SerializeField, Min(0f)] private float _recoverSeconds = 0.3f;
        [Tooltip("Degrees the arm goes up off the aim on the wind-up (negative raises it).")]
        [SerializeField] private float _windUpDegrees = -70f;
        [Tooltip("Degrees below the aim the arm comes down to on the strike.")]
        [SerializeField] private float _strikeDegrees = 40f;
        [Tooltip("How much the wrist turns the hand (and the weapon in it) on top of the arm on the wind-up, as a share of the swing.")]
        [SerializeField, Range(0f, 1.5f)] private float _wristShare = 0.8f;
        [Tooltip("The same on the strike: the arm reaches forward and the wrist brings the head down.")]
        [SerializeField, Range(0f, 3f)] private float _strikeWristShare = 0.8f;
        [Tooltip("How far the elbow bends at the full wind-up: the arm's reach shrinks by this share, pulling the hand to the shoulder.")]
        [SerializeField, Range(0f, 0.9f)] private float _windUpBend = 0.5f;
        [Tooltip("How far the arm straightens at the full strike: its reach grows by this share.")]
        [SerializeField, Range(0f, 0.5f)] private float _strikeExtend = 0.15f;
        [Tooltip("How long the holder's body holds still when the blow lands on something, seconds (the hit stop).")]
        [SerializeField, Min(0f)] private float _hitStopSeconds = 0.07f;

        private ICameraShakeService _cameraShakeService;
        private IVfxService _vfxService;

        private WeaponFeelProfile _profile;
        private MeleeSwing _swing;
        private bool _isViewOwned;
        private bool _hasPendingImpact;
        private Vector3 _impactPoint;
        private Vector3 _impactNormal;

        public Transform Muzzle => _muzzle;
        public int BlowCount { get; private set; }
        public bool IsBlowing => _swing != null && _swing.IsSwinging;
        public int LandedCount { get; private set; }
        public float HitStopSeconds => _hitStopSeconds;
        public float ArmPitchDegrees => _restArmDegrees + (_swing?.Angle ?? 0f);
        public float ArmReachScale => _swing?.ReachScale(_windUpBend, _strikeExtend) ?? 1f;
        public float WristPitchDegrees {
            get {
                float angle = _swing?.Angle ?? 0f;
                return _restWristDegrees + angle * (angle > 0f ? _strikeWristShare : _wristShare);
            }
        }

        [Inject]
        private void InjectDependencies(ICameraShakeService cameraShakeService, IVfxService vfxService) {
            _cameraShakeService = cameraShakeService;
            _vfxService = vfxService;
        }

        public void Bind(WeaponFeelProfile profile, IWeaponFeelFloor floor) {
            _profile = profile;
            _swing = new MeleeSwing(_windUpSeconds, _strikeSeconds, _holdSeconds, _recoverSeconds, _windUpDegrees,
                _strikeDegrees);
        }

        public void SetViewOwned(bool isViewOwned) =>
            _isViewOwned = isViewOwned;

        public void PresentFiring(bool isFiring, float readiness) {
        }

        public void PresentShot(in WeaponShotOutcome outcome) {
            _swing.Start();
            BlowCount++;
            _hasPendingImpact = outcome.IsImpact;
            _impactPoint = outcome.EndPoint;
            _impactNormal = outcome.Normal;
        }

        public void Advance(float deltaTime) {
            if (_swing.Advance(deltaTime))
                Land();
        }

        private void Land() {
            if (_hasPendingImpact == false)
                return;

            _hasPendingImpact = false;
            LandedCount++;
            if (_isViewOwned && _profile.ShotShake != null)
                _cameraShakeService.AddShake(_profile.ShotShake, 1f);

            VfxDefinition effect = _profile.ImpactEffect;
            if (effect == null)
                return;

            Vector3 normal = _impactNormal.sqrMagnitude > 0f ? _impactNormal : Vector3.up;
            _vfxService.Play(effect, _impactPoint, Quaternion.FromToRotation(Vector3.up, normal), _profile.ImpactEffectScale);
        }
    }
}
