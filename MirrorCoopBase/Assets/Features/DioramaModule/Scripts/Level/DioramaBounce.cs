using UnityEngine;

namespace Features.DioramaModule.Level {
    // A landing's squash: flat and wide for a moment, then back to its own shape in a few quick swings.
    public sealed class DioramaBounce {
        private const float SECONDS = 0.5f;
        private const float SQUASH = 0.16f;
        private const float SWINGS = 2.5f;

        private float _left;

        public void Kick() =>
            _left = SECONDS;

        // The scale to show now.
        public Vector3 Step(float deltaTime) {
            _left = Mathf.Max(0f, _left - deltaTime);
            float share = _left / SECONDS;
            float squash = SQUASH * share * share * Mathf.Cos((1f - share) * SWINGS * 2f * Mathf.PI);
            return new Vector3(1f + squash * 0.5f, 1f - squash, 1f + squash * 0.5f);
        }
    }
}
