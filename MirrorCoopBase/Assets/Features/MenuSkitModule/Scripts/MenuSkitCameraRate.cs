using UnityEngine;

namespace Features.MenuSkitModule {
    // Films for the television's screen at a television's frame rate, not at the game's: a second camera costs the menu
    // processor time on every frame it draws. Between its frames the screen keeps the last picture.
    [RequireComponent(typeof(Camera))]
    public sealed class MenuSkitCameraRate : MonoBehaviour {
        [SerializeField, Min(1f)] private float _framesPerSecond = 30f;

        private Camera _camera;
        private float _nextFrameTime;

        private void Awake() =>
            _camera = GetComponent<Camera>();

        // A camera just cut to draws at once, or the screen would hold the previous shot.
        private void OnEnable() =>
            _nextFrameTime = 0f;

        private void Update() {
            float now = Time.unscaledTime;
            _camera.enabled = now >= _nextFrameTime;
            if (_camera.enabled)
                _nextFrameTime = Mathf.Max(_nextFrameTime + 1f / _framesPerSecond, now);
        }
    }
}
