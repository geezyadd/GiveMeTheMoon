using UnityEngine;

namespace Features.GrappleModule {
    // The surface of a still rock of any shape, hollows and arches too: the nearest place on its triangles, which the
    // physics gives only for convex colliders. Kept in world space, so the rock must not move.
    public sealed class RockWalkMesh {
        private Vector3[] _corners = System.Array.Empty<Vector3>();

        public bool IsEmpty => _corners.Length == 0;

        public void Set(MeshCollider rock) {
            Mesh mesh = rock != null ? rock.sharedMesh : null;
            if (mesh == null || mesh.isReadable == false) {
                _corners = System.Array.Empty<Vector3>();
                return;
            }

            Vector3[] vertices = mesh.vertices;
            int[] triangles = mesh.triangles;
            Matrix4x4 place = rock.transform.localToWorldMatrix;
            _corners = new Vector3[triangles.Length];
            for (int i = 0; i < triangles.Length; i++)
                _corners[i] = place.MultiplyPoint3x4(vertices[triangles[i]]);
        }

        // The nearest place on the faces turned to the point, within reach of it.
        public bool TryClosest(Vector3 point, float reach, out Vector3 closest) {
            closest = point;
            float nearest = reach * reach;
            bool isFound = false;
            for (int i = 0; i < _corners.Length; i += 3) {
                Vector3 a = _corners[i];
                Vector3 b = _corners[i + 1];
                Vector3 c = _corners[i + 2];
                Vector3 face = Vector3.Cross(b - a, c - a);
                float height = Vector3.Dot(point - a, face);
                // Behind the face, or its plane alone is farther than the nearest place so far.
                if (height <= 0f || height * height > nearest * face.sqrMagnitude)
                    continue;

                Vector3 candidate = ClosestOnTriangle(point, a, b, c);
                float distance = (candidate - point).sqrMagnitude;
                if (distance >= nearest)
                    continue;

                nearest = distance;
                closest = candidate;
                isFound = true;
            }

            return isFound;
        }

        // By the regions round a triangle: its corners, its edges, its inside.
        private static Vector3 ClosestOnTriangle(Vector3 point, Vector3 a, Vector3 b, Vector3 c) {
            Vector3 ab = b - a;
            Vector3 ac = c - a;
            float abFromA = Vector3.Dot(ab, point - a);
            float acFromA = Vector3.Dot(ac, point - a);
            if (abFromA <= 0f && acFromA <= 0f)
                return a;

            float abFromB = Vector3.Dot(ab, point - b);
            float acFromB = Vector3.Dot(ac, point - b);
            if (abFromB >= 0f && acFromB <= abFromB)
                return b;

            float overAb = abFromA * acFromB - abFromB * acFromA;
            if (overAb <= 0f && abFromA >= 0f && abFromB <= 0f)
                return a + ab * (abFromA / (abFromA - abFromB));

            float abFromC = Vector3.Dot(ab, point - c);
            float acFromC = Vector3.Dot(ac, point - c);
            if (acFromC >= 0f && abFromC <= acFromC)
                return c;

            float overAc = abFromC * acFromA - abFromA * acFromC;
            if (overAc <= 0f && acFromA >= 0f && acFromC <= 0f)
                return a + ac * (acFromA / (acFromA - acFromC));

            float overBc = abFromB * acFromC - abFromC * acFromB;
            float alongB = acFromB - abFromB;
            float alongC = abFromC - acFromC;
            if (overBc <= 0f && alongB >= 0f && alongC >= 0f)
                return b + (c - b) * (alongB / (alongB + alongC));

            float sum = overBc + overAc + overAb;
            return sum > 0f ? a + ab * (overAc / sum) + ac * (overAb / sum) : a;
        }
    }
}
