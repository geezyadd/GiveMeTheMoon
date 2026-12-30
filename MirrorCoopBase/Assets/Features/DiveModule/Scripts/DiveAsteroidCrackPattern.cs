using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule {
    // One crack's lines over a rock's surface, grown in full from where it started: a few arms going out from the start
    // in a zigzag, some with side branches. Every point is put back on the surface by the projection (a point near the
    // surface to the surface point and its normal), so the lines follow the rock's shape. The same seed draws the same
    // crack on every peer. A line is a list of points from its root; a drawn crack shows a share of each line.
    public sealed class DiveAsteroidCrackPattern {
        private readonly List<List<DiveAsteroidCrackPoint>> _lines = new();

        public IReadOnlyList<List<DiveAsteroidCrackPoint>> Lines => _lines;

        public delegate bool SurfaceProjection(Vector3 near, out Vector3 point, out Vector3 normal);

        public DiveAsteroidCrackPattern(Vector3 start, Vector3 normal, int seed, float armLength, float stepLength,
                                        SurfaceProjection project) {
            var random = new System.Random(seed);
            int arms = 2 + random.Next(2);
            Vector3 first = AnyTangent(normal);
            float spread = 360f / arms;
            for (int i = 0; i < arms; i++) {
                float angle = spread * i + (float)(random.NextDouble() - 0.5) * spread * 0.5f;
                Vector3 direction = Quaternion.AngleAxis(angle, normal) * first;
                float length = armLength * Mathf.Lerp(0.7f, 1f, (float)random.NextDouble());
                AddLine(new DiveAsteroidCrackPoint(start, normal, 0f), direction, length, stepLength, random, project, 1);
            }
        }

        private void AddLine(DiveAsteroidCrackPoint root, Vector3 direction, float length, float stepLength,
                             System.Random random, SurfaceProjection project, int branchesLeft) {
            var line = new List<DiveAsteroidCrackPoint> { root };
            _lines.Add(line);
            int steps = Mathf.Max(1, Mathf.RoundToInt(length / Mathf.Max(stepLength, 0.0001f)));
            float step = length / steps;
            DiveAsteroidCrackPoint at = root;
            for (int i = 1; i <= steps; i++) {
                float turn = (float)(random.NextDouble() - 0.5) * 70f;
                direction = Quaternion.AngleAxis(turn, at.Normal) * direction;
                Vector3 near = at.Point + direction * step;
                if (project(near, out Vector3 point, out Vector3 normal) == false)
                    return;

                direction = Vector3.ProjectOnPlane(point - at.Point, normal).normalized;
                if (direction == Vector3.zero)
                    return;
                at = new DiveAsteroidCrackPoint(point, normal, Mathf.Lerp(root.Share, 1f, (float)i / steps));
                line.Add(at);

                if (branchesLeft > 0 && i < steps && random.NextDouble() < 0.3) {
                    float side = random.NextDouble() < 0.5 ? -1f : 1f;
                    Vector3 branch = Quaternion.AngleAxis(side * (35f + (float)random.NextDouble() * 25f), normal) * direction;
                    var branchRoot = new DiveAsteroidCrackPoint(point, normal, at.Share);
                    AddLine(branchRoot, branch, (length - step * i) * 0.5f, stepLength, random, project, branchesLeft - 1);
                }
            }
        }

        private static Vector3 AnyTangent(Vector3 normal) {
            Vector3 tangent = Vector3.Cross(normal, Vector3.up);
            if (tangent.sqrMagnitude < 0.01f)
                tangent = Vector3.Cross(normal, Vector3.right);
            return tangent.normalized;
        }
    }
}
