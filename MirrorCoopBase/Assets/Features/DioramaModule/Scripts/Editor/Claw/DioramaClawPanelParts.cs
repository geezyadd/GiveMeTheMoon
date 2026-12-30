using Features.DioramaModule.Editor.Cube;
using UnityEngine;

namespace Features.DioramaModule.Editor.Claw {
    // The meshes of the controls under the window. All of them stand out toward the watcher, along the blue axis backwards.
    public static class DioramaClawPanelParts {
        public static readonly Vector3 STICK = new(-1.7f, -0.95f, FACE);
        public static readonly Vector3 BUTTON = new(1.7f, -0.95f, FACE);

        private const float FACE = -DioramaClawBlocks.DEPTH - 1.55f;
        private const float HALF_WIDTH = 3.6f;
        private const float HALF_HEIGHT = 1.25f;
        private const float EDGE = 0.3f;
        private const float STICK_LENGTH = 1.05f;

        private static readonly Quaternion OUT = Quaternion.FromToRotation(Vector3.up, Vector3.back);

        public static Mesh BuildBoard() {
            var mesh = new ToyMeshBuilder();
            float height = STICK.y;
            mesh.Place = Matrix4x4.TRS(new Vector3(0f, height, FACE + 1.2f), OUT, Vector3.one);
            mesh.AddBox(Vector3.zero, new Vector3(HALF_WIDTH * 2f, 1.2f, HALF_HEIGHT * 2f), ToyColor.Plate, 0.3f, 0.55f);
            mesh.Place = Matrix4x4.identity;
            foreach (float side in new[] { -1f, 1f }) {
                ToyBeam.Add(mesh, new Vector3(-HALF_WIDTH, height + HALF_HEIGHT * side, FACE), new Vector3(HALF_WIDTH, height + HALF_HEIGHT * side, FACE), EDGE, ToyColor.Copper);
                ToyBeam.Add(mesh, new Vector3(HALF_WIDTH * side, height - HALF_HEIGHT - EDGE * 0.5f, FACE), new Vector3(HALF_WIDTH * side, height + HALF_HEIGHT + EDGE * 0.5f, FACE), EDGE, ToyColor.Copper);
            }

            AddRound(mesh, STICK, ToyColor.Groove, new(0.75f, 0f), new(0.72f, 0.1f), new(0.4f, 0.16f), new(0f, 0.17f));
            AddRound(mesh, BUTTON, ToyColor.Copper, new(1f, 0f), new(1f, 0.16f), new(0.85f, 0.24f), new(0f, 0.24f));
            return mesh.Build("ClawPanel");
        }

        public static Mesh BuildStick() {
            var mesh = new ToyMeshBuilder();
            AddRound(mesh, Vector3.zero, ToyColor.PalePlate, new(0.13f, 0f), new(0.13f, STICK_LENGTH));
            return mesh.Build("ClawStick");
        }

        public static Mesh BuildBall() {
            var mesh = new ToyMeshBuilder();
            mesh.AddRound(Vector3.back * STICK_LENGTH, 0.46f, GetBall(), 18, ToyColor.Copper);
            return mesh.Build("ClawBall");
        }

        public static Mesh BuildButton() {
            var mesh = new ToyMeshBuilder();
            AddRound(mesh, Vector3.zero, ToyColor.Copper, new(0.75f, 0f), new(0.75f, 0.42f), new(0.66f, 0.56f), new(0.4f, 0.64f), new(0f, 0.66f));
            return mesh.Build("ClawButton");
        }

        // Of radius one about the origin, as a profile.
        public static Vector2[] GetBall() {
            const int RINGS = 10;
            var ball = new Vector2[RINGS + 1];
            for (int i = 0; i <= RINGS; i++) {
                float angle = (i / (float)RINGS - 0.5f) * Mathf.PI;
                ball[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            }

            return ball;
        }

        private static void AddRound(ToyMeshBuilder mesh, Vector3 foot, ToyColor color, params Vector2[] profile) {
            mesh.Place = Matrix4x4.TRS(foot, OUT, Vector3.one);
            mesh.AddRound(Vector3.zero, 1f, profile, 24, color);
            mesh.Place = Matrix4x4.identity;
        }
    }
}
