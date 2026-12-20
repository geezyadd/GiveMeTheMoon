using UnityEngine;

namespace Features.GrappleModule {
    // The hop off the floor at the start of a rope flight: how much the body's upward speed changes each physics step.
    // The legs give the whole speed at once, then it is taken back as if gravity braked it, and only what the hop gave,
    // so at its top the body hangs at the hop's height and the rope's own pull is left as it is.
    public sealed class GrappleHop {
        private float _speedLeft;

        // How long the hop takes to its top, seconds.
        public static float Seconds(float height, float braking) =>
            braking > 0f ? Mathf.Sqrt(2f * Mathf.Max(height, 0f) / braking) : 0f;

        // The speed to add on the first step.
        public float Begin(float height, float braking) {
            _speedLeft = Mathf.Sqrt(2f * Mathf.Max(height, 0f) * Mathf.Max(braking, 0f));
            return _speedLeft;
        }

        // The speed to take off on every step after it.
        public float Step(float braking, float deltaTime) {
            float taken = Mathf.Min(_speedLeft, Mathf.Max(braking, 0f) * deltaTime);
            _speedLeft -= taken;
            return taken;
        }
    }
}
