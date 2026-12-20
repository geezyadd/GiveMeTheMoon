using UnityEngine;

namespace Features.OxygenModule.Scripts {
    // Whether a step went through the bubble's surface, either way, and where on it.
    public static class AirBubbleCrossing {
        public static bool TryFind(Vector3 center, float radius, Vector3 from, Vector3 to, out Vector3 direction) {
            float distanceBefore = Vector3.Distance(from, center);
            float distanceAfter = Vector3.Distance(to, center);
            direction = Vector3.zero;
            if (distanceBefore < radius == distanceAfter < radius)
                return false;

            float share = Mathf.InverseLerp(distanceBefore, distanceAfter, radius);
            direction = (Vector3.Lerp(from, to, share) - center).normalized;
            return true;
        }
    }
}
