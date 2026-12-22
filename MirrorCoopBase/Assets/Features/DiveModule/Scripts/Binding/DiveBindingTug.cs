using UnityEngine;

namespace Features.DiveModule.Binding {
    // The jerk of the binding bomb's ropes on one rock: it starts softly and only gets faster, so every rock, near or
    // far, comes together at the same moment, at its fastest. Offsets are from the ropes' centre.
    public static class DiveBindingTug {
        // How hard a rock off its way (pushed by another one) is brought back, per second.
        private const float CORRECTION_PER_SECOND = 10f;

        // The share of its first distance a rock still has to go.
        public static float RemainingShare(float seconds, float tugSeconds) {
            float passed = Mathf.Clamp01(seconds / tugSeconds);
            return 1f - passed * passed;
        }

        // The velocity that keeps the rock on its way, never faster than the limit.
        public static Vector3 VelocityAt(Vector3 firstOffset, Vector3 offset, float seconds, float tugSeconds, float maxSpeed) {
            float passed = Mathf.Clamp01(seconds / tugSeconds);
            Vector3 along = seconds < tugSeconds ? firstOffset * (-2f * passed / tugSeconds) : Vector3.zero;
            Vector3 correction = (firstOffset * RemainingShare(seconds, tugSeconds) - offset) * CORRECTION_PER_SECOND;
            return Vector3.ClampMagnitude(along + correction, maxSpeed);
        }
    }
}
