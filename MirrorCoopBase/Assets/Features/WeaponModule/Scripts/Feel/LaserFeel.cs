using Features.VfxModule;
using Features.WeaponModule.Scripts.Definitions;
using Features.WeaponModule.Scripts.Parts.Delivery;
using UnityEngine;
using Zenject;

namespace Features.WeaponModule.Scripts.Feel {
    // How a laser in a hand looks on one peer: a steady beam from the muzzle to where its shots end, with the profile's
    // impact effect where it burns. Every shot renews the beam, so it goes out by itself once they stop, whatever the
    // reason (the trigger, a swap, a drop).
    public sealed class LaserFeel : MonoBehaviour, IWeaponFeelPresenter {
        [SerializeField] private Transform _muzzle;
        [Tooltip("The beam: two points in world space.")]
        [SerializeField] private LineRenderer _beam;
        [SerializeField, Min(0f)] private float _beamWidth = 0.07f;
        [Tooltip("How much the beam's width trembles, as a share of it.")]
        [SerializeField, Range(0f, 1f)] private float _beamTremble = 0.35f;
        [Tooltip("How long the beam stays after a shot, seconds: longer than the pause between two shots.")]
        [SerializeField, Min(0.01f)] private float _beamHoldSeconds = 0.18f;
        [Tooltip("How fast the beam's end follows the shots, seconds.")]
        [SerializeField, Min(0.001f)] private float _beamFollowSeconds = 0.05f;

        private IVfxService _vfxService;
        private WeaponFeelProfile _profile;
        // From the muzzle to the last shot's end, so a moving holder carries the beam along.
        private Vector3 _target;
        private Vector3 _reach;
        private float _offTime;

        public Transform Muzzle => _muzzle;

        [Inject]
        private void InjectDependencies(IVfxService vfxService) =>
            _vfxService = vfxService;

        private void OnDisable() =>
            _beam.enabled = false;

        private void LateUpdate() {
            bool isOn = Time.time < _offTime;
            _beam.enabled = isOn;
            if (isOn == false)
                return;

            _reach = Vector3.Lerp(_reach, _target, 1f - Mathf.Exp(-Time.deltaTime / _beamFollowSeconds));
            _beam.SetPosition(0, _muzzle.position);
            _beam.SetPosition(1, _muzzle.position + _reach);
            _beam.widthMultiplier = _beamWidth * (1f - _beamTremble * Random.value);
        }

        public void Bind(WeaponFeelProfile profile, IWeaponFeelFloor floor) =>
            _profile = profile;

        public void SetViewOwned(bool isViewOwned) { }

        public void PresentFiring(bool isFiring, float readiness) { }

        public void PresentShot(in WeaponShotOutcome outcome) {
            _target = outcome.EndPoint - _muzzle.position;
            if (Time.time >= _offTime)
                _reach = _target;

            _offTime = Time.time + _beamHoldSeconds;
            if (outcome.IsImpact == false || _profile.ImpactEffect == null)
                return;

            Vector3 normal = outcome.Normal.sqrMagnitude > 0f ? outcome.Normal : Vector3.up;
            _vfxService.Play(_profile.ImpactEffect, outcome.EndPoint, Quaternion.FromToRotation(Vector3.up, normal),
                _profile.ImpactEffectScale);
        }

        public void Advance(float deltaTime) { }
    }
}
