using UnityEngine;

namespace Features.DiveModule.Sale {
    // A damped spring: a kick swells it, it springs back past its rest and settles at 0.
    public sealed class CrystalPulseSpring {
        private const float STEP_SECONDS = 1f / 240f;
        private const float LONGEST_FRAME_SECONDS = 0.1f;

        private float _velocity;

        public float Value { get; private set; }

        public bool IsAtRest => Mathf.Abs(Value) < 0.0002f && Mathf.Abs(_velocity) < 0.005f;

        // Alone, with no damping, the kick would swell it by this much.
        public void Kick(float swell, float pulsesPerSecond) =>
            _velocity += swell * AngularSpeed(pulsesPerSecond);

        public void Advance(float seconds, float pulsesPerSecond, float damping, float most) {
            float angularSpeed = AngularSpeed(pulsesPerSecond);
            for (float left = Mathf.Min(seconds, LONGEST_FRAME_SECONDS); left > 0f; left -= STEP_SECONDS) {
                float step = Mathf.Min(left, STEP_SECONDS);
                _velocity -= (angularSpeed * angularSpeed * Value + 2f * damping * angularSpeed * _velocity) * step;
                Value = Mathf.Clamp(Value + _velocity * step, -most, most);
            }

            if (IsAtRest) {
                Value = 0f;
                _velocity = 0f;
            }
        }

        private static float AngularSpeed(float pulsesPerSecond) =>
            2f * Mathf.PI * pulsesPerSecond;
    }
}
