using UnityEngine;

namespace Features.ActiveRagdollModule {
    // The height a standing body is held over: the ground's, with its small jumps eased out, as a suspension does. Feet
    // on stones touch a higher and a lower one by turns, many times a second, and the body must not bounce with each.
    // A step higher than the limit takes the body along at once.
    public sealed class GroundHeightEase {
        private float _lastHeight;
        private bool _hasLastHeight;
        private float _behind;

        // The height is relative to the carrier, so a rising deck is no jump. Returns how far from it the body is held.
        public float Step(float height, float seconds, float maxBehind, float deltaTime) {
            if (seconds <= 0f) {
                Reset();
                return 0f;
            }

            float jumped = _hasLastHeight ? height - _lastHeight : 0f;
            _lastHeight = height;
            _hasLastHeight = true;
            _behind = Mathf.Clamp(_behind - jumped, -maxBehind, maxBehind) * Mathf.Exp(-deltaTime / seconds);
            return _behind;
        }

        // The next height is relative to something else; what is not eased out yet stays.
        public void ForgetHeight() =>
            _hasLastHeight = false;

        public void Reset() {
            _hasLastHeight = false;
            _behind = 0f;
        }
    }
}
