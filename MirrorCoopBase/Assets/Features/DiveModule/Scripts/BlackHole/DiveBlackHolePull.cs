using UnityEngine;

namespace Features.DiveModule.BlackHole {
    // Where the black hole leads a rock: straight in from any side, above and below too, and round the hole on an orbit of
    // the rock's own, so the rocks swirl as a ball and not in one flat ring. Offsets are from the hole's centre.
    public static class DiveBlackHolePull {
        private const float MIN_LENGTH = 0.01f;
        // Closer than its speed over this the rock slows down to the centre, so it does not shake through it, per second.
        private const float SETTLE_PER_SECOND = 4f;

        public static Vector3 VelocityAt(Vector3 offset, Vector3 velocity, float pullSpeed, float swirlSpeed) {
            float distance = offset.magnitude;
            if (distance < MIN_LENGTH)
                return Vector3.zero;

            Vector3 outward = offset / distance;
            float near = Mathf.Min(1f, distance * SETTLE_PER_SECOND / Mathf.Max(pullSpeed, MIN_LENGTH));
            return (OrbitDirection(outward, velocity) * swirlSpeed - outward * pullSpeed) * near;
        }

        // The rock goes on round the way it already moves; one that does not move sideways starts on an orbit that
        // depends on the side it is on.
        private static Vector3 OrbitDirection(Vector3 outward, Vector3 velocity) {
            Vector3 sideways = Vector3.ProjectOnPlane(velocity, outward);
            if (sideways.sqrMagnitude > 1f)
                return sideways.normalized;

            Vector3 start = Vector3.ProjectOnPlane(new Vector3(outward.z, outward.x, outward.y), outward);
            return start.sqrMagnitude > MIN_LENGTH ? start.normalized : Vector3.ProjectOnPlane(Vector3.right, outward).normalized;
        }
    }
}
