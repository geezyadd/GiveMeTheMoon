using UnityEngine;

namespace Features.DioramaModule {
    // How far the camera is on its way into the diorama: 0 at the player's own view, 1 at the diorama's.
    public sealed class DioramaGlide {
        private float _share;

        public float Weight => Mathf.SmoothStep(0f, 1f, _share);

        public void MoveIn(float deltaSeconds, float seconds) =>
            _share = Mathf.MoveTowards(_share, 1f, deltaSeconds / seconds);
    }
}
