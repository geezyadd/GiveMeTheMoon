using UnityEngine;
using Zenject;

namespace Features.PoiEyeModule {
    // Every peer: the thin red beam from the eye to the player without the mark it is aiming at.
    public sealed class PoiEyeAimView : MonoBehaviour {
        [SerializeField] private PoiEye _poiEye;
        [Tooltip("A world-space line of two points.")]
        [SerializeField] private LineRenderer _beam;

        private IPoiEyePlayerFinder _poiEyePlayerFinder;

        [Inject]
        private void InjectDependencies(IPoiEyePlayerFinder poiEyePlayerFinder) =>
            _poiEyePlayerFinder = poiEyePlayerFinder;

        private void LateUpdate() {
            bool isAiming = _poiEyePlayerFinder.TryFind(_poiEye.AimTargetId, out Transform target);
            _beam.enabled = isAiming;
            if (isAiming == false)
                return;

            _beam.SetPosition(0, _poiEye.Eye.position);
            _beam.SetPosition(1, target.position);
        }
    }
}
