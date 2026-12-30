using UnityEngine;

namespace Features.DiveModule.Progress {
    // The arc the new stock's light flies along: up over the straight line and down into the shop, easing in and out.
    public static class DiveStockTrailArc {
        public static Vector3 PointAt(Vector3 from, Vector3 to, float arcShare, float share) {
            float eased = share * share * (3f - 2f * share);
            Vector3 point = Vector3.Lerp(from, to, eased);
            float rise = Vector3.Distance(from, to) * arcShare * 4f * eased * (1f - eased);
            return point + Vector3.up * rise;
        }
    }
}
