using UnityEngine;

namespace Features.DiveModule.Binding {
    // The jerk of the binding bomb's ropes on one rock: it only gets faster, so every rock, near or far, strikes the
    // others at the same moment, at its fastest. Offsets are from the ropes' centre.
    public static class DiveBindingTug {
        // How hard a rock off its way (pushed by something) is brought back, per second.
        private const float CORRECTION_PER_SECOND = 20f;

        // The share of its way a rock still has to go.
        public static float RemainingShare(float seconds, float tugSeconds) {
            float passed = Mathf.Clamp01(seconds / tugSeconds);
            return 1f - passed * passed;
        }

        // The velocity that has the rock where it belongs after the coming physics step, never faster than the limit.
        public static Vector3 VelocityAt(Vector3 first, Vector3 target, Vector3 offset, float seconds, float step,
            float tugSeconds, float maxSpeed) {
            Vector3 way = first - target;
            float left = RemainingShare(seconds, tugSeconds);
            Vector3 along = way * ((RemainingShare(seconds + step, tugSeconds) - left) / step);
            Vector3 correction = (target + way * left - offset) * CORRECTION_PER_SECOND;
            return Vector3.ClampMagnitude(along + correction, maxSpeed);
        }
    }
}
