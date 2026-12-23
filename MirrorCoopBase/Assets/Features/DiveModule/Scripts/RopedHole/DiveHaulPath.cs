using UnityEngine;

namespace Features.DiveModule.RopedHole {
    // A rock's way as ropes haul it onto its orbit: from rest where it hangs, faster and faster in, bending into the
    // orbit, where it arrives with the orbit's own velocity. Offsets are from the hole's centre.
    public static class DiveHaulPath {
        // How far along the orbit from its own side a rock comes in, degrees: this bends its way.
        private const float ORBIT_DEGREES = 60f;

        public static Vector3 TargetOf(Vector3 first, Vector3 axis, float distance) =>
            Quaternion.AngleAxis(ORBIT_DEGREES, axis) * first.normalized * distance;

        public static Vector3 OffsetAt(Vector3 first, Vector3 target, Vector3 lastVelocity, float seconds, float haulSeconds) {
            float passed = Mathf.Clamp01(seconds / haulSeconds);
            float squared = passed * passed;
            float cubed = squared * passed;
            return first * (2f * cubed - 3f * squared + 1f) + target * (3f * squared - 2f * cubed)
                + lastVelocity * ((cubed - squared) * haulSeconds);
        }
    }
}
