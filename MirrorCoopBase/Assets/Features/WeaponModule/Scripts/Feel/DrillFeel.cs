using Features.CameraModule.Contracts;
using Features.VfxModule;
using Features.WeaponModule.Scripts.Definitions;
using Features.WeaponModule.Scripts.Parts.Delivery;
using UnityEngine;
using Zenject;

namespace Features.WeaponModule.Scripts.Feel {
    // How a drill in a hand looks and feels on one peer: while the trigger is held its bit spins up (the fire mode's
    // readiness) and the drill shakes in the hand (the profile's recoil noise); every bite that touches something throws
    // the profile's impact effect where it bit and gives the holder's view the profile's shot shake. The holder drives it
    // every frame with Advance.
    public sealed class DrillFeel : MonoBehaviour, IWeaponFeelPresenter {
        [Tooltip("The point the bite is measured from, at the hand.")]
        [SerializeField] private Transform _muzzle;
        [Tooltip("The bit: spins round its own forward axis.")]
        [SerializeField] private Transform _bit;
        [Tooltip("The whole model: shakes while drilling.")]
        [SerializeField] private Transform _shakeRoot;
        [SerializeField, Min(0f)] private float _fullSpinDegreesPerSecond = 1800f;

        private ICameraShakeService _cameraShakeService;
        private IVfxService _vfxService;

        private WeaponFeelProfile _profile;
        private BarrelSpin _spin;
        private RecoilJitter _shake;
        private bool _isViewOwned;
        private bool _isFiring;
        private float _readiness;

        public Transform Muzzle => _muzzle;

        [Inject]
        private void InjectDependencies(ICameraShakeService cameraShakeService, IVfxService vfxService) {
            _cameraShakeService = cameraShakeService;
            _vfxService = vfxService;
        }

        public void Bind(WeaponFeelProfile profile, IWeaponFeelFloor floor) {
            _profile = profile;
            _spin ??= new BarrelSpin(_bit, _fullSpinDegreesPerSecond);
            _shake ??= new RecoilJitter(_shakeRoot, profile);
        }

        public void SetViewOwned(bool isViewOwned) =>
            _isViewOwned = isViewOwned;

        public void PresentFiring(bool isFiring, float readiness) {
            _isFiring = isFiring;
            _readiness = readiness;
        }

        public void PresentShot(in WeaponShotOutcome outcome) {
            if (outcome.IsImpact == false)
                return;

            if (_isViewOwned && _profile.ShotShake != null)
                _cameraShakeService.AddShake(_profile.ShotShake, 1f);

            VfxDefinition effect = _profile.ImpactEffect;
            if (effect == null)
                return;

            Vector3 normal = outcome.Normal.sqrMagnitude > 0f ? outcome.Normal : Vector3.up;
            _vfxService.Play(effect, outcome.EndPoint, Quaternion.FromToRotation(Vector3.up, normal), _profile.ImpactEffectScale);
        }

        public void Advance(float deltaTime) {
            _spin?.Advance(_readiness, deltaTime);
            _shake?.Advance(_isFiring, deltaTime);
        }
    }
}
