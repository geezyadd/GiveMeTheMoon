using System;
using Features.PoiEyeModule.Core;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PoiEyeModule {
    // Every peer: the eye shows its signal by colour and by shape, so it reads without colour too: closed on green
    // (and asleep, grey), half open on yellow, wide open on red. While it aims at someone or is about to shoot it is
    // wide open in any signal and turns to them (else to the last one it shot at, or down the bridge); its halo
    // flashes from the choice of a target until the shot leaves.
    public sealed class PoiEyeSignalView : MonoBehaviour {
        [SerializeField] private PoiEye _poiEye;
        [Tooltip("The closed eye (asleep, green).")]
        [SerializeField] private GameObject _closedEye;
        [Tooltip("The open eyeball (yellow, red); it turns to the eye's target.")]
        [SerializeField] private Transform _openEye;
        [Tooltip("The upper lid shown over the open eye on yellow.")]
        [SerializeField] private GameObject _halfLid;
        [Tooltip("What the open eye looks at when it looks at nobody.")]
        [SerializeField] private Transform _restLookAt;
        [Tooltip("Coloured by the signal.")]
        [SerializeField] private Renderer[] _signalRenderers = new Renderer[0];
        [Tooltip("The halo around the eye; it flashes before a shot.")]
        [SerializeField] private Renderer _halo;
        [SerializeField] private Material _asleepMaterial;
        [SerializeField] private Material _greenMaterial;
        [SerializeField] private Material _yellowMaterial;
        [SerializeField] private Material _redMaterial;
        [SerializeField] private Material _flashMaterial;

        private IPoiEyePlayerFinder _poiEyePlayerFinder;
        private PoiEyeConfiguration _poiEyeConfiguration;
        private double _flashUntil;

        [Inject]
        private void InjectDependencies(IPoiEyePlayerFinder poiEyePlayerFinder, PoiEyeConfiguration poiEyeConfiguration) {
            _poiEyePlayerFinder = poiEyePlayerFinder;
            _poiEyeConfiguration = poiEyeConfiguration;
        }

        private void OnEnable() =>
            _poiEye.OnShotShown += OnShotShown;

        private void OnDisable() =>
            _poiEye.OnShotShown -= OnShotShown;

        private void LateUpdate() {
            bool isFlashing = NetworkTime.time < _flashUntil;
            bool isAiming = _poiEyePlayerFinder.TryFind(_poiEye.AimTargetId, out Transform aimTarget);
            ShowShape(_poiEye.Signal, isAiming || isFlashing);
            _halo.sharedMaterial = isFlashing ? _flashMaterial : SignalMaterial(_poiEye.Signal);
            Turn(isAiming ? aimTarget.position : LookAt());
        }

        private void ShowShape(PoiEyeSignal signal, bool isAttacking) {
            bool isOpen = isAttacking || signal == PoiEyeSignal.Yellow || signal == PoiEyeSignal.Red;
            _closedEye.SetActive(isOpen == false);
            _openEye.gameObject.SetActive(isOpen);
            _halfLid.SetActive(isAttacking == false && signal == PoiEyeSignal.Yellow);
            Material material = SignalMaterial(signal);
            for (int i = 0; i < _signalRenderers.Length; i++)
                _signalRenderers[i].sharedMaterial = material;
        }

        private Vector3 LookAt() =>
            _poiEyePlayerFinder.TryFind(_poiEye.LookTargetId, out Transform target) ? target.position : _restLookAt.position;

        private void Turn(Vector3 lookAt) {
            Quaternion toward = Quaternion.LookRotation(lookAt - _openEye.position);
            _openEye.rotation = Quaternion.RotateTowards(_openEye.rotation, toward, _poiEyeConfiguration.TurnDegreesPerSecond * Time.deltaTime);
        }

        private Material SignalMaterial(PoiEyeSignal signal) {
            switch (signal) {
                case PoiEyeSignal.Asleep:
                case PoiEyeSignal.Finished:
                    return _asleepMaterial;
                case PoiEyeSignal.Green:
                    return _greenMaterial;
                case PoiEyeSignal.Yellow:
                    return _yellowMaterial;
                case PoiEyeSignal.Red:
                    return _redMaterial;
                default:
                    throw new ArgumentOutOfRangeException(nameof(signal), signal, "The eye has no look for this signal.");
            }
        }

        private void OnShotShown(string targetId, double firesAt) =>
            _flashUntil = Math.Max(_flashUntil, firesAt);
    }
}
