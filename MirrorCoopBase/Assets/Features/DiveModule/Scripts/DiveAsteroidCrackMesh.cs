using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule {
    // Builds the mesh of an asteroid's cracks: every line a thin strip lying on the surface, lifted a little off it,
    // drawn up to its crack's growth and narrowing toward the tip.
    public sealed class DiveAsteroidCrackMesh {
        private readonly List<Vector3> _vertices = new();
        private readonly List<int> _triangles = new();

        public void Build(Mesh mesh, IReadOnlyList<DiveAsteroidCrackPattern> patterns, IReadOnlyList<float> growths,
                          float width, float lift) {
            _vertices.Clear();
            _triangles.Clear();
            for (int i = 0; i < patterns.Count; i++) {
                if (patterns[i] == null || growths[i] <= 0f)
                    continue;
                foreach (List<DiveAsteroidCrackPoint> line in patterns[i].Lines)
                    AddStrip(line, growths[i], width * Mathf.Sqrt(growths[i]), lift);
            }

            mesh.Clear();
            mesh.SetVertices(_vertices);
            mesh.SetTriangles(_triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
        }

        private void AddStrip(List<DiveAsteroidCrackPoint> line, float growth, float width, float lift) {
            int first = _vertices.Count;
            int count = 0;
            for (int i = 0; i < line.Count; i++) {
                DiveAsteroidCrackPoint point = line[i];
                if (point.Share > growth) {
                    if (i == 0)
                        return;
                    DiveAsteroidCrackPoint previous = line[i - 1];
                    float t = Mathf.InverseLerp(previous.Share, point.Share, growth);
                    point = new DiveAsteroidCrackPoint(Vector3.Lerp(previous.Point, point.Point, t),
                        Vector3.Slerp(previous.Normal, point.Normal, t), growth);
                    AddPair(point, Along(line, i, point.Point), growth, width, lift);
                    count++;
                    break;
                }
                AddPair(point, Along(line, i, point.Point), growth, width, lift);
                count++;
            }

            for (int i = 0; i + 1 < count; i++) {
                int a = first + i * 2;
                _triangles.Add(a);
                _triangles.Add(a + 2);
                _triangles.Add(a + 1);
                _triangles.Add(a + 1);
                _triangles.Add(a + 2);
                _triangles.Add(a + 3);
            }
        }

        private void AddPair(DiveAsteroidCrackPoint point, Vector3 along, float growth, float width, float lift) {
            float taper = Mathf.Lerp(1f, 0.2f, growth > 0f ? Mathf.Clamp01(point.Share / growth) : 1f);
            Vector3 side = Vector3.Cross(point.Normal, along).normalized * (width * taper * 0.5f);
            Vector3 centre = point.Point + point.Normal * lift;
            _vertices.Add(centre - side);
            _vertices.Add(centre + side);
        }

        // The line's way at a point: from the point before to the one after (to the given end for the last one drawn).
        private static Vector3 Along(List<DiveAsteroidCrackPoint> line, int index, Vector3 at) {
            Vector3 before = index > 0 ? line[index - 1].Point : at;
            Vector3 after = index + 1 < line.Count ? line[index + 1].Point : at;
            Vector3 way = after - before;
            return way.sqrMagnitude > 0f ? way : line.Count > 1 ? line[1].Point - line[0].Point : Vector3.forward;
        }
    }
}
