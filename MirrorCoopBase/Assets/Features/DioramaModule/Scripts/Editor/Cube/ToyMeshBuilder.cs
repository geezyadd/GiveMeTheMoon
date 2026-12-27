using System.Collections.Generic;
using UnityEngine;

namespace Features.DioramaModule.Editor.Cube {
    // Collects flat and round pieces of the toy station into one mesh. A piece's colour is a column of the palette texture,
    // and how high on it (0 dark, 1 light) is how the column's gradient is read.
    public sealed class ToyMeshBuilder {
        private readonly List<Vector3> _vertices = new();
        private readonly List<Vector3> _normals = new();
        private readonly List<Vector2> _uvs = new();
        private readonly List<int> _triangles = new();

        public Matrix4x4 Place { get; set; } = Matrix4x4.identity;

        // Clockwise as seen from outside.
        public void AddQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, ToyColor color, Vector4 light) {
            Vector3 normal = Vector3.Cross(b - a, c - a);
            if (normal.sqrMagnitude < 1e-10f)
                normal = Vector3.Cross(c - a, d - a);

            int first = _vertices.Count;
            AddVertex(a, normal, color, light.x);
            AddVertex(b, normal, color, light.y);
            AddVertex(c, normal, color, light.z);
            AddVertex(d, normal, color, light.w);
            AddTriangle(first, first + 1, first + 2);
            AddTriangle(first, first + 2, first + 3);
        }

        public void AddQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, ToyColor color, float light) =>
            AddQuad(a, b, c, d, color, Vector4.one * light);

        // Without a bottom.
        public void AddBox(Vector3 foot, Vector3 size, ToyColor color, float shade, float light) {
            Vector3 up = Vector3.up * size.y;
            foreach (Vector3 side in new[] { Vector3.right, Vector3.forward, Vector3.left, Vector3.back }) {
                Vector3 right = Vector3.Cross(side, Vector3.up);
                Vector3 outer = foot + Vector3.Scale(side, size) * 0.5f;
                Vector3 half = Vector3.Scale(right, size) * 0.5f;
                AddQuad(outer - half, outer - half + up, outer + half + up, outer + half, color,
                    new Vector4(shade, light, light, shade));
            }

            Vector3 x = Vector3.right * size.x * 0.5f;
            Vector3 z = Vector3.forward * size.z * 0.5f;
            AddQuad(foot + up - x - z, foot + up - x + z, foot + up + x + z, foot + up + x - z, color, light);
        }

        // A round body about its own up: the points of the profile are (radius, height) from the bottom to the top.
        public void AddRound(Vector3 foot, float scale, IReadOnlyList<Vector2> profile, int sides, ToyColor color) {
            int first = _vertices.Count;
            float top = profile[^1].y;
            for (int ring = 0; ring < profile.Count; ring++) {
                Vector2 along = profile[Mathf.Min(ring + 1, profile.Count - 1)] - profile[Mathf.Max(ring - 1, 0)];
                for (int side = 0; side <= sides; side++) {
                    float angle = side * 2f * Mathf.PI / sides;
                    var outward = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                    Vector3 point = foot + (outward * profile[ring].x + Vector3.up * profile[ring].y) * scale;
                    AddVertex(point, outward * along.y - Vector3.up * along.x, color, profile[ring].y / top);
                }
            }

            int row = sides + 1;
            for (int ring = 0; ring + 1 < profile.Count; ring++)
                for (int side = 0; side < sides; side++) {
                    int corner = first + ring * row + side;
                    AddTriangle(corner, corner + row, corner + 1);
                    AddTriangle(corner + 1, corner + row, corner + row + 1);
                }
        }

        // A smooth skin through rows of points; seen from the side where the rows go to the right when the columns go up. High
        // points get more light.
        public void AddSurface(Vector3[,] points, ToyColor color, float low, float high) {
            int rows = points.GetLength(0);
            int columns = points.GetLength(1);
            bool isClosed = (points[0, 0] - points[0, columns - 1]).sqrMagnitude < 1e-6f;
            int first = _vertices.Count;
            for (int row = 0; row < rows; row++)
                for (int column = 0; column < columns; column++) {
                    int before = column > 0 ? column - 1 : isClosed ? columns - 2 : 0;
                    int after = column + 1 < columns ? column + 1 : isClosed ? 1 : column;
                    Vector3 up = points[row, after] - points[row, before];
                    Vector3 right = points[Mathf.Min(row + 1, rows - 1), column] - points[Mathf.Max(row - 1, 0), column];
                    AddVertex(points[row, column], Vector3.Cross(up, right), color, Mathf.InverseLerp(low, high, points[row, column].y));
                }

            for (int row = 0; row + 1 < rows; row++)
                for (int column = 0; column + 1 < columns; column++) {
                    int corner = first + row * columns + column;
                    AddTriangle(corner, corner + 1, corner + columns + 1);
                    AddTriangle(corner, corner + columns + 1, corner + columns);
                }
        }

        public Mesh Build(string name) {
            var mesh = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.SetVertices(_vertices);
            mesh.SetNormals(_normals);
            mesh.SetUVs(0, _uvs);
            mesh.SetTriangles(_triangles, 0);
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            return mesh;
        }

        private void AddVertex(Vector3 point, Vector3 normal, ToyColor color, float light) {
            _vertices.Add(Place.MultiplyPoint3x4(point));
            _normals.Add(Place.MultiplyVector(normal).normalized);
            _uvs.Add(ToyPalette.GetUv(color, light));
        }

        private void AddTriangle(int a, int b, int c) {
            _triangles.Add(a);
            _triangles.Add(b);
            _triangles.Add(c);
        }
    }
}
