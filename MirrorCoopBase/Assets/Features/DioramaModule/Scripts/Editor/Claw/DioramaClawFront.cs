using Features.DioramaModule.Editor.Cube;
using UnityEngine;

namespace Features.DioramaModule.Editor.Claw {
    // The side of the toy machine the watcher sees: the plinth, the sill that hides the floor, the booth's front with its
    // window, the posts and the sign with its bulbs, which hides the end of the claw's cable.
    public static class DioramaClawFront {
        private const float LEFT = DioramaClawBlocks.LEFT;
        private const float RIGHT = DioramaClawBlocks.RIGHT;
        private const float DIVIDER = DioramaClawBlocks.DIVIDER;
        private const float MIDDLE = DioramaClawBlocks.MIDDLE;
        private const float BAR = DioramaClawBlocks.BAR;
        private const float FACE = -DioramaClawBlocks.DEPTH - 0.1f;
        private const float SILL = 1.4f;
        private const float SIGN_LOW = 12.7f;
        private const float SIGN_HIGH = 15f;
        private const float SIGN_FACE = FACE - 0.5f;
        private const float SIGN_OUT = 0.5f;
        private const float PLINTH_LOW = -1.9f;
        private const float PLINTH_FACE = FACE - 0.7f;
        private const float PLINTH_OUT = 0.7f;

        public static Mesh Build() {
            var mesh = new ToyMeshBuilder();
            float width = RIGHT - LEFT;
            AddPanel(mesh, LEFT, DIVIDER, 0f, SILL, FACE, new Vector2Int(5, 1), ToyColor.Plate);
            AddBooth(mesh);
            foreach (float x in new[] { LEFT, DIVIDER, RIGHT })
                Bar(mesh, new Vector3(x, 0f, FACE), new Vector3(x, SIGN_LOW + 0.2f, FACE), BAR);
            Bar(mesh, new Vector3(LEFT, SILL, FACE), new Vector3(DIVIDER, SILL, FACE), BAR);

            AddBlock(mesh, PLINTH_LOW, 0f, PLINTH_FACE, PLINTH_OUT, new Vector2Int(7, 1), ToyColor.PalePlate);
            AddBlock(mesh, SIGN_LOW, SIGN_HIGH, SIGN_FACE, SIGN_OUT, new Vector2Int(7, 1), ToyColor.Plate);
            // The top of the plinth and the underside of the sign.
            mesh.AddBox(new Vector3(MIDDLE, -0.35f, (PLINTH_FACE + FACE) * 0.5f), new Vector3(width + PLINTH_OUT * 2f, 0.33f, FACE - PLINTH_FACE + 0.3f), ToyColor.PalePlate, 0.3f, 0.8f);
            return mesh.Build("ClawFront");
        }

        public static Mesh BuildBulbs() {
            const float STEP = 0.86f;
            var mesh = new ToyMeshBuilder();
            var dome = new Vector2[] { new(0.17f, 0f), new(0.16f, 0.08f), new(0.1f, 0.15f), new(0f, 0.18f) };
            float half = (RIGHT - LEFT) * 0.5f + SIGN_OUT - 0.5f;
            int count = Mathf.RoundToInt(half * 2f / STEP);
            foreach (float y in new[] { SIGN_LOW, SIGN_HIGH })
                for (int i = 0; i <= count; i++) {
                    float x = Mathf.Lerp(MIDDLE - half, MIDDLE + half, i / (float)count);
                    mesh.Place = Matrix4x4.TRS(new Vector3(x, y, SIGN_FACE - BAR * 0.5f), Quaternion.FromToRotation(Vector3.up, Vector3.back), Vector3.one);
                    mesh.AddRound(Vector3.zero, 1f, dome, 10, ToyColor.Sign);
                }

            return mesh.Build("ClawBulbs");
        }

        private static void AddBooth(ToyMeshBuilder mesh) {
            const float LOW = DioramaClawBlocks.SHELF_HEIGHT;
            const float HIGH = LOW + DioramaClawBlocks.NICHE_HEIGHT;
            AddPanel(mesh, DIVIDER, RIGHT, 0f, LOW, FACE, new Vector2Int(1, 2), ToyColor.PalePlate);
            AddPanel(mesh, DIVIDER, RIGHT, HIGH, SIGN_LOW, FACE, new Vector2Int(1, 1), ToyColor.PalePlate);
            foreach (float y in new[] { LOW, HIGH })
                Bar(mesh, new Vector3(DIVIDER, y, FACE), new Vector3(RIGHT, y, FACE), BAR);
        }

        // Right across the machine and a little beyond it, with copper along its edges.
        private static void AddBlock(ToyMeshBuilder mesh, float low, float high, float face, float beyond, Vector2Int count, ToyColor color) {
            float left = LEFT - beyond;
            float right = RIGHT + beyond;
            AddPanel(mesh, left, right, low, high, face, count, color);
            foreach (float y in new[] { low, high })
                Bar(mesh, new Vector3(left, y, face), new Vector3(right, y, face), BAR);
            foreach (float x in new[] { left, right })
                Bar(mesh, new Vector3(x, low - BAR * 0.5f, face), new Vector3(x, high + BAR * 0.5f, face), BAR * 1.15f);
        }

        private static void AddPanel(ToyMeshBuilder mesh, float left, float right, float low, float high, float face, Vector2Int count, ToyColor color) =>
            ToyBoard.AddWall(mesh, new Vector3((left + right) * 0.5f, (low + high) * 0.5f, face), Vector3.back, count, new Vector2(right - left, high - low), color);

        private static void Bar(ToyMeshBuilder mesh, Vector3 from, Vector3 to, float width) =>
            ToyBeam.Add(mesh, from, to, width, ToyColor.Copper);
    }
}
