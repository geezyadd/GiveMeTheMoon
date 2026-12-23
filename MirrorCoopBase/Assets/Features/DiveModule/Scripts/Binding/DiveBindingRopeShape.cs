using UnityEngine;

namespace Features.DiveModule.Binding {
    // Where a point of a binding bomb's rope lies: on the straight line, bent aside by a bow (deepest in the middle) and by
    // waves that run along it; both ends stay in place.
    public static class DiveBindingRopeShape {
        public static Vector3 PointAt(Vector3 start, Vector3 end, float along, Vector3 aside, float bow, float wave,
            float bends, float phase) {
            Vector3 way = end - start;
            Vector3 across = Vector3.Cross(way.normalized, aside);
            float middle = 4f * along * (1f - along);
            float turn = along * bends * Mathf.PI * 2f - phase;
            return start + way * along
                + aside * (middle * (bow + wave * Mathf.Sin(turn)))
                + across * (middle * wave * 0.6f * Mathf.Cos(turn * 1.3f));
        }

        // A direction across the rope's way.
        public static Vector3 AsideOf(Vector3 way, Vector3 random) {
            Vector3 aside = Vector3.ProjectOnPlane(random, way);
            if (aside.sqrMagnitude < 0.0001f)
                aside = Vector3.Cross(way, Mathf.Abs(way.normalized.y) < 0.9f ? Vector3.up : Vector3.right);

            return aside.normalized;
        }
    }
}
