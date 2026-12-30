using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // The trails off the yellow plane's wing tips, there all the way.
    public sealed class YellowPlaneTrails : MonoBehaviour {
        [SerializeField] private YellowPlane _plane;
        [SerializeField] private PlaneTrail[] _tips;

        private void Update() {
            foreach (PlaneTrail tip in _tips)
                tip.Show(_plane.IsVanishing ? 0f : 1f);
        }
    }
}
