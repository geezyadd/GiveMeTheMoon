using UnityEngine;

namespace Features.DiveModule {
    // Finds the point of a rock's surface over a point near it, seen from outside the rock along the line through its
    // middle.
    public static class DiveRockSurface {
        public static bool Project(Collider surface, Vector3 near, out Vector3 point, out Vector3 normal) {
            Bounds bounds = surface.bounds;
            float reach = bounds.extents.magnitude * 2f;
            Vector3 outward = near - bounds.center;
            if (outward.sqrMagnitude < 0.000001f)
                outward = Vector3.up;
            var ray = new Ray(bounds.center + outward.normalized * reach, -outward.normalized);
            if (surface.Raycast(ray, out RaycastHit hit, reach * 2f)) {
                point = hit.point;
                normal = hit.normal;
                return true;
            }
            point = near;
            normal = outward.normalized;
            return false;
        }

        // The same in a transform's own space.
        public static bool ProjectIn(Transform space, Collider surface, Vector3 near, out Vector3 point, out Vector3 normal) {
            bool isFound = Project(surface, space.TransformPoint(near), out Vector3 worldPoint, out Vector3 worldNormal);
            point = space.InverseTransformPoint(worldPoint);
            normal = space.InverseTransformDirection(worldNormal).normalized;
            return isFound;
        }
    }
}
