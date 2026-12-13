using Features.CameraModule.Contracts;
using Features.VfxModule;
using Features.WeaponModule.Scripts.Definitions;
using Features.WeaponModule.Scripts.Parts.Delivery;
using UnityEngine;
using Zenject;

namespace Features.WeaponModule.Scripts.Feel {
    // How a melee weapon in a hand (the hammer) looks and feels on one peer: every blow swings the model round its
    // grip (wind-up, strike, return), and when the strike lands on something the profile's impact effect plays where
    // it struck and the holder's view gets a short kick. The blow itself was decided when it was pressed; the swing
    // only shows it, the impact waiting for the strike to land. The holder drives it every frame with Advance.
    public sealed class MeleeSwingFeel : MonoBehaviour, IWeaponFeelPresenter {
        [Tooltip("The point the blow is measured from, at the hand: it does not swing.")]
        [SerializeField] private Transform _muzzle;
        [Tooltip("The model's pivot at the grip; the swing pitches it round its X axis.")]
        [SerializeField] private Transform _swingPivot;
        [SerializeField, Min(0f)] private float _windUpSeconds = 0.08f;
        [SerializeField, Min(0f)] private float _strikeSeconds = 0.07f;
        [SerializeField, Min(0f)] private float _recoverSeconds = 0.3f;
        [Tooltip("Degrees the head goes back on the wind-up (negative raises it).")]
        [SerializeField] private float _windUpDegrees = -55f;
        [Tooltip("Degrees past rest the head comes down to on the strike.")]
        [SerializeField] private float _strikeDegrees = 35f;

        private ICameraShakeService _cameraShakeService;
        private IVfxService _vfxService;

        private WeaponFeelProfile _profile;
        private MeleeSwing _swing;
        private Quaternion _restRotation;
        private bool _isViewOwned;
        private bool _hasPendingImpact;
        private Vector3 _impactPoint;
        private Vector3 _impactNormal;

        public Transform Muzzle => _muzzle;

        [Inject]
        private void InjectDependencies(ICameraShakeService cameraShakeService, IVfxService vfxService) {
            _cameraShakeService = cameraShakeService;
            _vfxService = vfxService;
        }

        public void Bind(WeaponFeelProfile profile, IWeaponFeelFloor floor) {
            _profile = profile;
            _restRotation = _swingPivot.localRotation;
            _swing = new MeleeSwing(_windUpSeconds, _strikeSeconds, _recoverSeconds, _windUpDegrees, _strikeDegrees);
        }

        public void SetViewOwned(bool isViewOwned) =>
            _isViewOwned = isViewOwned;

        public void PresentFiring(bool isFiring, float readiness) {
        }

        public void PresentShot(in WeaponShotOutcome outcome) {
            _swing.Start();
            _hasPendingImpact = outcome.IsImpact;
            _impactPoint = outcome.EndPoint;
            _impactNormal = outcome.Normal;
        }

        public void Advance(float deltaTime) {
            bool landed = _swing.Advance(deltaTime);
            _swingPivot.localRotation = _restRotation * Quaternion.Euler(_swing.Angle, 0f, 0f);
            if (landed)
                Land();
        }

        private void Land() {
            if (_hasPendingImpact == false)
                return;

            _hasPendingImpact = false;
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
