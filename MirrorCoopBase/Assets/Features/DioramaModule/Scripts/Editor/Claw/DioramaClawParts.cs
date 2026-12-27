using Features.DioramaModule.Editor.Cube;
using UnityEngine;

namespace Features.DioramaModule.Editor.Claw {
    // The meshes of what moves in the toy machine: the claw and the bars round the shelf.
    public static class DioramaClawParts {
        public const float FINGER_PIVOT = 0.42f;
        public const float HEAD_HEIGHT = 3.1f;

        // About its upper end, which is on the head; it hangs down and away along the blue axis.
        public static Mesh BuildFinger() {
            var mesh = new ToyMeshBuilder();
            Vector3[] points = {
                new(0f, 0f, 0f), new(0f, -0.45f, 0.45f), new(0f, -1.2f, 0.66f), new(0f, -2.05f, 0.66f), new(0f, -2.7f, 0.42f),
                new(0f, -3.05f, 0.1f)
            };
            for (int i = 0; i + 1 < points.Length; i++) {
                bool isTip = i + 2 == points.Length;
                ToyBeam.Add(mesh, points[i], points[i + 1], GetWidth(i), isTip ? 0.12f : GetWidth(i + 1), isTip ? ToyColor.Copper : ToyColor.PalePlate);
            }

            AddKnuckle(mesh, points[0], 0.24f);
            AddKnuckle(mesh, points[2], 0.22f);
            AddKnuckle(mesh, points[4], 0.2f);
            return mesh.Build("ClawFinger");
        }

        public static Mesh BuildHead() {
            var mesh = new ToyMeshBuilder();
            var plate = new Vector2[] { new(0f, -0.42f), new(0.5f, -0.38f), new(0.62f, -0.2f), new(0.62f, 0f) };
            var dome = new Vector2[] { new(0.62f, 0f), new(0.8f, 0.04f), new(0.8f, 0.2f), new(0.72f, 0.42f), new(0.5f, 0.68f), new(0.26f, 0.8f), new(0.26f, 1.05f), new(0f, 1.05f) };
            mesh.AddRound(Vector3.zero, 1f, plate, 20, ToyColor.Groove);
            mesh.AddRound(Vector3.zero, 1f, dome, 20, ToyColor.Copper);
            return mesh.Build("ClawHead");
        }

        // One metre high.
        public static Mesh BuildCable() {
            var mesh = new ToyMeshBuilder();
            mesh.AddRound(Vector3.zero, 1f, new Vector2[] { new(0.12f, 0f), new(0.12f, 1f) }, 10, ToyColor.PalePlate);
            return mesh.Build("ClawCable");
        }

        // The gate round the shelf's three open sides.
        public static Mesh BuildBars() {
            const float LOW = DioramaClawBlocks.SHELF_HEIGHT;
            const float HEIGHT = 2.6f;
            const float STEP = 0.55f;
            const float INSET = 0.12f;
            const float BACK = DioramaClawBlocks.NICHE_BACK - INSET;
            const float FRONT = DioramaClawBlocks.NICHE_FRONT + INSET;
            const float RIGHT = DioramaClawBlocks.DIVIDER;
            const float LEFT = DioramaClawBlocks.SHELF_START + INSET;
            var mesh = new ToyMeshBuilder();
            foreach (float z in new[] { FRONT, BACK }) {
                for (float x = LEFT; x < RIGHT - 0.2f; x += STEP)
                    AddRod(mesh, new Vector3(x, LOW, z), HEIGHT);
                ToyBeam.Add(mesh, new Vector3(LEFT, LOW + HEIGHT, z), new Vector3(RIGHT, LOW + HEIGHT, z), 0.18f, ToyColor.Copper);
            }

            for (float z = FRONT + STEP; z < BACK - 0.2f; z += STEP)
                AddRod(mesh, new Vector3(LEFT, LOW, z), HEIGHT);
            ToyBeam.Add(mesh, new Vector3(LEFT, LOW + HEIGHT, FRONT), new Vector3(LEFT, LOW + HEIGHT, BACK), 0.18f, ToyColor.Copper);
            return mesh.Build("ClawBars");
        }

        private static float GetWidth(int point) =>
            0.34f - point * 0.028f;

        private static void AddRod(ToyMeshBuilder mesh, Vector3 foot, float height) =>
            mesh.AddRound(foot, 1f, new Vector2[] { new(0.05f, 0f), new(0.05f, height) }, 8, ToyColor.Copper);

        // A disc across the finger.
        private static void AddKnuckle(ToyMeshBuilder mesh, Vector3 middle, float radius) {
            float half = radius * 0.95f;
            mesh.Place = Matrix4x4.TRS(middle, Quaternion.Euler(0f, 0f, 90f), Vector3.one);
            var disc = new Vector2[] { new(0f, -half), new(radius * 0.8f, -half), new(radius, -half * 0.7f), new(radius, half * 0.7f), new(radius * 0.8f, half), new(0f, half) };
            mesh.AddRound(Vector3.zero, 1f, disc, 14, ToyColor.Copper);
            mesh.Place = Matrix4x4.identity;
        }
    }
}
