using Features.DioramaModule.Editor.Cube;
using Features.DioramaModule.Maze;
using UnityEngine;

namespace Features.DioramaModule.Editor.Maze {
    // The maze's floor, its walls with copper tops that read as lines from above.
    public static class DioramaMazeBlocks {
        public const float WALL_HEIGHT = 3.8f;
        public const float WALL_WIDTH = 0.4f;
        public const float HALF = DioramaMazeLayout.SIZE * DioramaMazeLayout.CELL_METERS * 0.5f;

        private const float POST_WIDTH = 0.6f;
        private const float CAP_HEIGHT = 0.22f;
        private const float CAP_REACH = 0.1f;
        private const float RIM = 1.1f;
        private const float THICKNESS = 1.4f;

        public static Mesh BuildFloor() {
            var mesh = new ToyMeshBuilder();
            DioramaCubePlates.AddBoard(mesh, DioramaMazeLayout.SIZE, DioramaMazeLayout.CELL_METERS);
            float width = (HALF + RIM) * 2f;
            mesh.AddBox(Vector3.down * (THICKNESS + 0.2f), new Vector3(width, THICKNESS, width), ToyColor.Plate, 0.1f, 0.4f);
            var rock = new Vector2[] { new(0f, 0f), new(HALF * 0.4f, 2f), new(HALF * 0.85f, 6f), new(HALF * 1.2f, 9f) };
            mesh.AddRound(Vector3.down * 10.2f, 1f, rock, 11, ToyColor.Stone);
            return mesh.Build("MazeFloor");
        }

        // Along the blue axis, from post to post.
        public static Mesh BuildWall() {
            var mesh = new ToyMeshBuilder();
            AddWall(mesh, Vector3.zero, WALL_WIDTH, DioramaMazeLayout.CELL_METERS - POST_WIDTH);
            return mesh.Build("MazeWall");
        }

        // What always stands: the outer walls and the posts.
        public static Mesh BuildFrame() {
            var mesh = new ToyMeshBuilder();
            for (int y = 0; y <= DioramaMazeLayout.SIZE; y++)
                for (int x = 0; x <= DioramaMazeLayout.SIZE; x++)
                    AddWall(mesh, GetCorner(x, y), POST_WIDTH, POST_WIDTH);

            for (int side = 0; side < 4; side++) {
                Quaternion turn = Quaternion.Euler(0f, side * 90f, 0f);
                for (int i = 0; i < DioramaMazeLayout.SIZE; i++) {
                    float along = (i + 0.5f) * DioramaMazeLayout.CELL_METERS - HALF;
                    mesh.Place = Matrix4x4.TRS(turn * new Vector3(HALF, 0f, along), turn, Vector3.one);
                    AddWall(mesh, Vector3.zero, WALL_WIDTH, DioramaMazeLayout.CELL_METERS - POST_WIDTH);
                }
            }

            return mesh.Build("MazeFrame");
        }

        public static Vector3 GetCorner(int x, int y) =>
            new(x * DioramaMazeLayout.CELL_METERS - HALF, 0f, y * DioramaMazeLayout.CELL_METERS - HALF);

        private static void AddWall(ToyMeshBuilder mesh, Vector3 foot, float width, float length) {
            mesh.AddBox(foot, new Vector3(width, WALL_HEIGHT, length), ToyColor.Plate, 0.25f, 0.8f);
            var cap = new Vector3(width + CAP_REACH, CAP_HEIGHT, length + CAP_REACH);
            mesh.AddBox(foot + Vector3.up * WALL_HEIGHT, cap, ToyColor.Copper, 0.5f, 0.9f);
        }
    }
}
