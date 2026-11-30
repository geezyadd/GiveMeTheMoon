using Features.CameraModule.Contracts;
using Features.WeaponModule.Scripts.Definitions;
using Features.VfxModule;
using Features.WeaponModule.Scripts.Parts.Delivery;
using UnityEngine;
using Zenject;

namespace Features.WeaponModule.Scripts.Feel {
    // How a single-shot gun in a hand looks and feels on one peer, by its WeaponFeelProfile: a muzzle flash and a
    // recoil kick on every shot, a tracer to where it landed, an impact (the profile's impact effect when it has one,
    // the burst of sparks, chips and dust otherwise) and, for the player who holds it, a short view kick. Every effect comes from a pool made at Bind. The holder drives it every frame with
    // Advance. Fired tracers fly on by themselves (Update), held or not, so a gun put away never leaves them frozen in
    // the air for the next draw to carry on.
    public sealed class HandGunFeel : MonoBehaviour, IWeaponFeelPresenter {
        private const string EFFECTS_ROOT_NAME = "WeaponFeelEffects";

        [SerializeField] private Transform _muzzle;
        [SerializeField] private Transform _recoilRoot;
        [SerializeField] private Transform _tracerTemplate;
        [SerializeField] private ParticleSystem _muzzleGlow;
        [SerializeField] private Light _muzzleLight;
        [SerializeField] private ParticleSystem _impactFlash;
        [SerializeField] private ParticleSystem _impactSparks;
        [SerializeField] private ParticleSystem _impactDebris;
        [SerializeField] private ParticleSystem _impactDust;

        private ICameraShakeService _cameraShakeService;
        private IVfxService _vfxService;

        private WeaponFeelProfile _profile;
        private Transform _effectsRoot;
        private MuzzleFlash _muzzleFlash;
        private RecoilKick _recoilKick;
        private TracerStream _tracers;
        private ImpactBursts _impacts;
        private bool _isViewOwned;
        private int _shots;

        public Transform Muzzle => _muzzle;

        [Inject]
        private void InjectDependencies(ICameraShakeService cameraShakeService, IVfxService vfxService) {
            _cameraShakeService = cameraShakeService;
            _vfxService = vfxService;
        }

        private void Update() =>
            _tracers?.Advance(Time.deltaTime);

        private void OnDestroy() {
            if (_effectsRoot != null)
                Destroy(_effectsRoot.gameObject);
        }

        public void Bind(WeaponFeelProfile profile, IWeaponFeelFloor floor) {
            _profile = profile;
            _effectsRoot = new GameObject(EFFECTS_ROOT_NAME).transform;
            _effectsRoot.SetParent(floor.Frame, false);
            _tracerTemplate.gameObject.SetActive(false);
            _muzzleFlash = new MuzzleFlash(_muzzleGlow, _muzzleLight, profile);
            _recoilKick = new RecoilKick(_recoilRoot, profile);
            _tracers = new TracerStream(_effectsRoot, _tracerTemplate, floor.Frame, profile);
            _impacts = new ImpactBursts(_impactFlash, _impactSparks, _impactDebris, _impactDust, floor.Frame, profile);
        }

        // Only the player who holds the gun feels its kick.
        public void SetViewOwned(bool isViewOwned) =>
            _isViewOwned = isViewOwned;

        // A single-shot gun shows only its shots: nothing lasts while the trigger is held.
        public void PresentFiring(bool isFiring, float readiness) {
        }

        public void PresentShot(in WeaponShotOutcome outcome) {
            _shots++;
            _recoilKick.Kick();
            _muzzleFlash.Flash();
            if (_shots % _profile.TracerEveryNthShot == 0)
                _tracers.Launch(_muzzle.position, outcome.EndPoint);

            if (_isViewOwned)
                _cameraShakeService.AddShake(_profile.ShotShake, 1f);

            if (outcome.IsImpact)
                PresentImpact(outcome);
        }

        public void Advance(float deltaTime) {
            _muzzleFlash.Advance(deltaTime);
            _recoilKick.Advance(deltaTime);
        }

        private void PresentImpact(in WeaponShotOutcome outcome) {
            VfxDefinition effect = _profile.ImpactEffect;
            if (effect == null) {
                _impacts.Emit(outcome.EndPoint, outcome.Normal);
                return;
            }

            Vector3 normal = outcome.Normal.sqrMagnitude > 0f ? outcome.Normal : Vector3.up;
            _vfxService.Play(effect, outcome.EndPoint, Quaternion.FromToRotation(Vector3.up, normal), _profile.ImpactEffectScale);
        }
    }
}
