using Features.AudioModule;
using Features.CameraModule.Contracts;
using Features.VfxModule;
using Features.WeaponModule.Contracts;
using Features.WeaponModule.Scripts.Definitions;
using Features.WeaponModule.Scripts.Parts.Delivery;
using UnityEngine;
using Zenject;

namespace Features.WeaponModule.Scripts.Feel {
    // How a drill in a hand looks and feels on one peer: while the trigger is held its bit spins up (the fire mode's
    // readiness) and the holder's arm leans in and jerks (DrillArmShake through IWeaponArmSwing: the hand's grip moves
    // the arm, and the drill, held as the hand holds it, jerks with the hand); every bite that touches something throws
    // the profile's impact effect where it bit and gives the holder's view the profile's shot shake; the holder's own
    // bites are reported to LocalDrillBiteModel. The profile's firing loop sounds while it runs (DrillSound). The holder drives it every frame with Advance.
    public sealed class DrillFeel : MonoBehaviour, IWeaponFeelPresenter, IWeaponArmSwing {
        [Tooltip("The point the bite is measured from, at the hand.")]
        [SerializeField] private Transform _muzzle;
        [Tooltip("The bit: spins round its own forward axis.")]
        [SerializeField] private Transform _bit;
        [Tooltip("The beam, shown at any distance once it is bought; empty: none.")]
        [SerializeField] private WeaponBeam _beam;
        [SerializeField, Min(0f)] private float _fullSpinDegreesPerSecond = 1800f;
        [Header("The arm while drilling")]
        [Tooltip("How long the arm's shake takes to fade in when drilling starts and to settle after it, seconds.")]
        [SerializeField, Min(0f)] private float _shakeSettleSeconds = 0.12f;
        [Tooltip("How fast the arm jerks, noise steps a second: the ragdoll arm lags its goal by about 0.1 s and smooths faster jerks out.")]
        [SerializeField, Min(0f)] private float _shakeFrequency = 5f;
        [Tooltip("How far the arm jerks up and down off the aim, degrees.")]
        [SerializeField, Min(0f)] private float _shakePitchDegrees = 14f;
        [Tooltip("How far the wrist jerks the hand round the palm, degrees.")]
        [SerializeField, Min(0f)] private float _shakeWristDegrees = 20f;
        [Tooltip("How far the arm jerks in and out, as a share of its reach.")]
        [SerializeField, Min(0f)] private float _shakeReachShare = 0.06f;
        [Tooltip("How far the arm leans into the drill while drilling, as a share of its reach.")]
        [SerializeField, Min(0f)] private float _pushReachShare = 0.05f;

        private ICameraShakeService _cameraShakeService;
        private IVfxService _vfxService;
        private LocalDrillBiteModel _biteModel;
        private IAudioService _audioService;

        private WeaponFeelProfile _profile;
        private BarrelSpin _spin;
        private DrillArmShake _shake;
        private DrillSound _sound;
        private bool _isViewOwned;
        private bool _isFiring;
        private float _readiness;
        private int _presentedFrame = -1;

        public Transform Muzzle => _muzzle;
        public float ArmPitchDegrees => _shake?.PitchDegrees ?? 0f;
        public float ArmReachScale => _shake?.ReachScale ?? 1f;
        public float WristPitchDegrees => _shake?.WristDegrees ?? 0f;

        [Inject]
        private void InjectDependencies(ICameraShakeService cameraShakeService, IVfxService vfxService,
            LocalDrillBiteModel biteModel, IAudioService audioService) {
            _cameraShakeService = cameraShakeService;
            _vfxService = vfxService;
            _biteModel = biteModel;
            _audioService = audioService;
        }

        public void Bind(WeaponFeelProfile profile, IWeaponFeelFloor floor) {
            _profile = profile;
            _spin ??= new BarrelSpin(_bit, _fullSpinDegreesPerSecond);
            _shake = new DrillArmShake(_shakeSettleSeconds, _shakeFrequency, _shakePitchDegrees, _shakeWristDegrees,
                _shakeReachShare, _pushReachShare);
        }

        // A drill let go of in the middle of drilling is presented no more, so a frame without it ends the sound.
        // The sound is made when it is first needed: Bind runs in the item's Awake, which can come before the injection.
        private void LateUpdate() {
            bool isRunning = _isFiring && _presentedFrame == Time.frameCount;
            if (isRunning && _sound == null && _audioService != null)
                _sound = new DrillSound(_audioService, _profile.FiringLoopSound);
            _sound?.Show(isRunning, _muzzle.position);
        }

        private void OnDisable() =>
            _sound?.Show(false, _muzzle.position);

        private void OnDestroy() =>
            _sound?.Dispose();

        public void SetViewOwned(bool isViewOwned) =>
            _isViewOwned = isViewOwned;

        public void PresentFiring(bool isFiring, float readiness) {
            _isFiring = isFiring;
            _readiness = readiness;
            _presentedFrame = Time.frameCount;
        }

        public void PresentShot(in WeaponShotOutcome outcome) {
            bool isBeamAlone = _beam != null && _beam.Show(outcome);
            if (outcome.IsImpact == false)
                return;

            // The beam alone does not jerk the holder.
            bool isFelt = _isViewOwned && isBeamAlone == false;
            if (isFelt)
                _biteModel?.Report(outcome.EndPoint, outcome.Normal);

            if (isFelt && _profile.ShotShake != null)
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
