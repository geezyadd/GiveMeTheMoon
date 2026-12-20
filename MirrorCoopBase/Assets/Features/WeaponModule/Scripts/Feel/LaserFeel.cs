using Features.VfxModule;
using Features.WeaponModule.Scripts.Definitions;
using Features.WeaponModule.Scripts.Parts.Delivery;
using UnityEngine;
using Zenject;

namespace Features.WeaponModule.Scripts.Feel {
    // How a laser in a hand looks on one peer: its beam (WeaponBeam) and the profile's impact effect where it burns.
    public sealed class LaserFeel : MonoBehaviour, IWeaponFeelPresenter {
        [SerializeField] private Transform _muzzle;
        [SerializeField] private WeaponBeam _beam;

        private IVfxService _vfxService;
        private WeaponFeelProfile _profile;

        public Transform Muzzle => _muzzle;

        [Inject]
        private void InjectDependencies(IVfxService vfxService) =>
            _vfxService = vfxService;

        public void Bind(WeaponFeelProfile profile, IWeaponFeelFloor floor) =>
            _profile = profile;

        public void SetViewOwned(bool isViewOwned) { }

        public void PresentFiring(bool isFiring, float readiness) { }

        public void PresentShot(in WeaponShotOutcome outcome) {
            _beam.TryShow(outcome);
            if (outcome.IsImpact == false || _profile.ImpactEffect == null)
                return;

            Vector3 normal = outcome.Normal.sqrMagnitude > 0f ? outcome.Normal : Vector3.up;
            _vfxService.Play(_profile.ImpactEffect, outcome.EndPoint, Quaternion.FromToRotation(Vector3.up, normal),
                _profile.ImpactEffectScale);
        }

        public void Advance(float deltaTime) { }
    }
}
