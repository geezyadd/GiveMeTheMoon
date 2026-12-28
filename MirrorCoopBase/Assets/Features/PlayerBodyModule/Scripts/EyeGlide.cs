using UnityEngine;

namespace Features.PlayerBodyModule {
    // The eye flies on from where it was for a moment and eases onto its new place: a body that wakes at speed stands still for
    // a frame or two before the physics gets it going, and the view must not stop with it.
    public sealed class EyeGlide {
        private Vector3 _from;
        private Vector3 _velocity;
        private float _startedAt;
        private float _seconds;

        public void Begin(Vector3 from, Vector3 velocity, float seconds, float time) {
            _from = from;
            _velocity = velocity;
            _seconds = seconds;
            _startedAt = time;
        }

        public void Stop() =>
            _seconds = 0f;

        public void Shift(Vector3 delta) =>
            _from += delta;

        public Vector3 Place(Vector3 eye, float time) {
            float passed = time - _startedAt;
            if (passed >= _seconds)
                return eye;

            return Vector3.Lerp(_from + _velocity * passed, eye, Mathf.SmoothStep(0f, 1f, passed / _seconds));
        }
    }
}
