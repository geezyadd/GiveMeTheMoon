using Features.DioramaModule.Cube;
using UnityEngine;

namespace Features.DioramaModule.Editor.Cube {
    // The cube's body and the raft: station plates with grooves between them and copper edges. The cells differ in colour
    // like a board's, so that three by three is seen at once.
    public static class DioramaCubePlates {
        public const float CELL = 3.2f;
        public const float HALF = DioramaFaceMaze.SIZE * CELL * 0.5f;

        private const float GROOVE = 0.09f;
        private const float GROOVE_DEPTH = 0.14f;
        private const float BEVEL = 0.12f;
        private const float EDGE = 0.32f;

        private static readonly Vector3[] SIDES = { Vector3.right, Vector3.forward, Vector3.left, Vector3.back };

        // In the cell's middle, on the floor, in the face's axes.
        public static Vector3 GetSpot(Vector2Int cell) =>
            new((cell.x - DioramaFaceMaze.MIDDLE) * CELL, 0f, (cell.y - DioramaFaceMaze.MIDDLE) * CELL);

        public static Mesh BuildCube() {
            var mesh = new ToyMeshBuilder();
            for (int face = 0; face < DioramaCubeMaze.FACES; face++) {
                Quaternion turn = DioramaCubeMaze.GetFaceTurn(face);
                mesh.Place = Matrix4x4.TRS(turn * Vector3.up * HALF, turn, Vector3.one);
                AddBoard(mesh, DioramaFaceMaze.SIZE, CELL);
                for (int side = 0; side < DioramaCubeSides.COUNT; side++) {
                    int next = DioramaCubeMaze.GetAcross(face, side).face;
                    if (next > face)
                        AddEdge(mesh, ((DioramaCubeSide)side).Out());
                }
            }

            return mesh.Build("CubePlates");
        }

        // A small piece of a station's deck on a rock. Its top is at the given height over its origin.
        public static Mesh BuildRaft(float size, float height) {
            var mesh = new ToyMeshBuilder();
            float half = size * 0.5f;
            mesh.Place = Matrix4x4.Translate(Vector3.up * height);
            AddBoard(mesh, 2, half);
            mesh.Place = Matrix4x4.identity;
            foreach (Vector3 side in SIDES) {
                Vector3 right = Vector3.Cross(side, Vector3.up);
                Vector3 outer = side * half;
                Vector3 top = Vector3.up * height;
                mesh.AddQuad(outer - right * half, outer - right * half + top, outer + right * half + top, outer + right * half,
                    ToyColor.Copper, new Vector4(0.2f, 0.9f, 0.9f, 0.2f));
            }

            mesh.AddQuad(new Vector3(-half, 0f, half), new Vector3(-half, 0f, -half), new Vector3(half, 0f, -half),
                new Vector3(half, 0f, half), ToyColor.Groove, 0.2f);
            var root = new Vector2[] { new(0f, 0f), new(0.45f, 0.35f), new(0.8f, 1f), new(half * 0.92f, 1.6f) };
            mesh.AddRound(Vector3.down * 1.6f, 1f, root, 7, ToyColor.Stone);
            return mesh.Build("CubeRaft");
        }

        // Plates in the plane of the origin; the grooves go under it.
        public static void AddBoard(ToyMeshBuilder mesh, int count, float cell) {
            float half = count * cell * 0.5f;
            Vector3 low = Vector3.down * GROOVE_DEPTH;
            mesh.AddQuad(new Vector3(-half, 0f, -half) + low, new Vector3(-half, 0f, half) + low,
                new Vector3(half, 0f, half) + low, new Vector3(half, 0f, -half) + low, ToyColor.Groove, 0.5f);
            for (int y = 0; y < count; y++)
                for (int x = 0; x < count; x++) {
                    var middle = new Vector3((x + 0.5f) * cell - half, 0f, (y + 0.5f) * cell - half);
                    AddPlate(mesh, middle, cell * 0.5f - GROOVE, (x + y) % 2 == 0 ? ToyColor.PalePlate : ToyColor.Plate);
                }
        }

        private static void AddPlate(ToyMeshBuilder mesh, Vector3 middle, float half, ToyColor color) {
            float inner = half - BEVEL;
            AddSquare(mesh, middle, inner, color, 0.75f);
            foreach (Vector3 side in SIDES) {
                Vector3 right = Vector3.Cross(side, Vector3.up);
                Vector3 low = middle + Vector3.down * GROOVE_DEPTH;
                mesh.AddQuad(low + (side - right) * half, middle + (side - right) * inner, middle + (side + right) * inner,
                    low + (side + right) * half, color, new Vector4(0.3f, 1f, 1f, 0.3f));
            }

            // A panel let into the plate.
            AddSquare(mesh, middle + Vector3.up * 0.004f, inner * 0.72f, color, 0.55f);
        }

        private static void AddSquare(ToyMeshBuilder mesh, Vector3 middle, float half, ToyColor color, float light) =>
            mesh.AddQuad(middle + new Vector3(-half, 0f, -half), middle + new Vector3(-half, 0f, half),
                middle + new Vector3(half, 0f, half), middle + new Vector3(half, 0f, -half), color, light);

        // A copper corner over the cube's edge, flat enough to walk over.
        private static void AddEdge(ToyMeshBuilder mesh, Vector3 side) {
            const float lift = 0.03f;
            const float cut = 0.1f;
            Vector3 right = Vector3.Cross(side, Vector3.up) * (HALF + lift);
            Vector3 up = Vector3.up;
            Vector3 innerTop = side * (HALF - EDGE) + up * lift;
            Vector3 outerTop = side * (HALF - cut) + up * lift;
            Vector3 upperOut = side * (HALF + lift) - up * cut;
            Vector3 lowerOut = side * (HALF + lift) - up * EDGE;
            AddStrip(mesh, outerTop, innerTop, right, 0.8f);
            AddStrip(mesh, upperOut, outerTop, right, 1f);
            AddStrip(mesh, lowerOut, upperOut, right, 0.8f);
        }

        private static void AddStrip(ToyMeshBuilder mesh, Vector3 low, Vector3 high, Vector3 right, float light) =>
            mesh.AddQuad(low - right, high - right, high + right, low + right, ToyColor.Copper, light);
    }
}
