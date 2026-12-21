using UnityEngine;

namespace Features.CameraModule.Scripts.ViewFade {
    // How surfaces in the third-person camera's way fade into dots (CameraViewFade).
    [CreateAssetMenu(menuName = "Game/View Fade Configuration", fileName = "ViewFadeConfiguration_Default")]
    public sealed class ViewFadeConfiguration : ScriptableObject {
        [Tooltip("Nothing is left of a surface this near the camera, metres.")]
        [SerializeField, Min(0f)] private float _goneMeters = 0.3f;
        [Tooltip("A surface is solid from this far off the camera on, metres.")]
        [SerializeField, Min(0.01f)] private float _solidMeters = 1.4f;
        [Tooltip("The way to the player's body is cleared this wide around the body, metres.")]
        [SerializeField, Min(0f)] private float _wayRadius = 0.6f;
        [Tooltip("From this far off the middle of the way a surface is solid again, metres at the body.")]
        [SerializeField, Min(0.01f)] private float _wayEdgeRadius = 1.3f;
        [Tooltip("The way ends this far before the middle of the body, metres.")]
        [SerializeField, Min(0f)] private float _wayEndMeters = 0.6f;
        [Tooltip("The share of the dots left of a surface in the way, so that it is still seen.")]
        [SerializeField, Range(0f, 1f)] private float _dotsLeft = 0.2f;
        [Tooltip("A dot's size on a screen 1080 pixels high, pixels.")]
        [SerializeField, Min(1f)] private float _dotPixels = 2f;
        [Tooltip("How fast the fade comes and goes with the third-person view, seconds.")]
        [SerializeField, Min(0.01f)] private float _switchSeconds = 0.25f;

        public float GoneMeters => _goneMeters;
        public float SolidMeters => _solidMeters;
        public float WayRadius => _wayRadius;
        public float WayEdgeRadius => _wayEdgeRadius;
        public float WayEndMeters => _wayEndMeters;
        public float DotsLeft => _dotsLeft;
        public float DotPixels => _dotPixels;
        public float SwitchSeconds => _switchSeconds;
    }
}
