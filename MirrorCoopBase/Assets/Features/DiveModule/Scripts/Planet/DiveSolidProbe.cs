using UnityEngine;

namespace Features.DiveModule.Planet {
    // Whether a ball touches a closed mesh collider of any shape or lies inside it: the physics' own overlap tells only of
    // the surface of a mesh that is not convex.
    public sealed class DiveSolidProbe {
        private const int MAX_CROSSINGS = 32;
        // Past a face the next ray starts, metres.
        private const float STEP = 0.01f;

        private readonly Collider[] _touched = new Collider[64];

        public bool Touches(MeshCollider solid, Vector3 point, float radius) {
            if (solid.bounds.SqrDistance(point) > radius * radius)
                return false;

            int count = Physics.OverlapSphereNonAlloc(point, radius, _touched, 1 << solid.gameObject.layer,
                QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if (_touched[i] == solid)
                    return true;

            return IsInside(solid, point);
        }

        // A ray sees only the faces turned to it: from outside to a point inside there is one more way in than out.
        private static bool IsInside(MeshCollider solid, Vector3 point) {
            Vector3 outside = point + Vector3.up * (solid.bounds.size.magnitude + 1f);
            return CountFaces(solid, outside, point) > CountFaces(solid, point, outside);
        }

        private static int CountFaces(MeshCollider solid, Vector3 from, Vector3 to) {
            Vector3 direction = (to - from).normalized;
            float left = Vector3.Distance(from, to);
            int count = 0;
            while (count < MAX_CROSSINGS && left > 0f && solid.Raycast(new Ray(from, direction), out RaycastHit hit, left)) {
                count++;
                from = hit.point + direction * STEP;
                left -= hit.distance + STEP;
            }

            return count;
        }
    }
}
