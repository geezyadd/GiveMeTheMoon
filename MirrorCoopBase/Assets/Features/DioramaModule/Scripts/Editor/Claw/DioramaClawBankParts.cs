using Features.DioramaModule.Editor.Cube;
using UnityEngine;

namespace Features.DioramaModule.Editor.Claw {
    // The meshes of the money box: a round monster who keeps the prize behind the teeth. The pot stands on its origin; the
    // lid is built about its hinge, on the right side of the pot's rim.
    public static class DioramaClawBankParts {
        public const float HALF = 1.6f;
        // Where a runner stands in it.
        public const float FLOOR = 4f;
        public const float HINGE_HEIGHT = 6f;
        public const float EYE = 0.62f;

        private const float RIM_HEIGHT = 4.3f;
        private const float TOOTH = 0.8f;
        private const int TEETH = 8;

        public static Vector3 GetEye(int index) =>
            new(-HALF + (index == 0 ? -0.66f : 0.66f), 1.25f, -1.05f);

        public static Mesh BuildPot() {
            var mesh = new ToyMeshBuilder();
            var pot = new Vector2[] {
                new(0f, 0f), new(1.15f, 0f), new(1.42f, 0.25f), new(1.6f, 1f), new(1.62f, 2f), new(1.5f, 3.1f), new(1.42f, 3.8f), new(1.5f, 4.05f),
                new(1.6f, 4.2f), new(1.55f, RIM_HEIGHT), new(1.35f, RIM_HEIGHT)
            };
            mesh.AddRound(Vector3.zero, 1f, pot, 32, ToyColor.Copper);
            return mesh.Build("ClawBankPot");
        }

        // The dark inside of the pot, the hinge.
        public static Mesh BuildPotTrim() {
            var mesh = new ToyMeshBuilder();
            mesh.AddRound(Vector3.zero, 1f, new Vector2[] { new(1.36f, RIM_HEIGHT), new(1.3f, FLOOR), new(0f, FLOOR) }, 32, ToyColor.Groove);
            ToyBeam.Add(mesh, new Vector3(HALF - 0.1f, RIM_HEIGHT - 0.6f, 0f), new Vector3(HALF, HINGE_HEIGHT, 0f), 0.4f, ToyColor.Copper);
            mesh.Place = Matrix4x4.TRS(new Vector3(HALF, HINGE_HEIGHT, 0f), Quaternion.Euler(90f, 0f, 0f), Vector3.one);
            mesh.AddRound(Vector3.zero, 1f, new Vector2[] { new(0f, -0.4f), new(0.3f, -0.4f), new(0.3f, 0.4f), new(0f, 0.4f) }, 14, ToyColor.Copper);
            return mesh.Build("ClawBankTrim");
        }

        public static Mesh BuildPotTeeth() =>
            BuildTeeth("ClawBankPotTeeth", new Vector3(0f, RIM_HEIGHT - 0.05f, 0f), Quaternion.identity, 0f);

        public static Mesh BuildLid() {
            var mesh = new ToyMeshBuilder();
            var lid = new Vector2[] {
                new(1.35f, -0.02f), new(1.55f, -0.04f), new(1.64f, 0.08f), new(1.62f, 0.4f), new(1.48f, 0.85f), new(1.18f, 1.25f), new(0.75f, 1.52f),
                new(0.3f, 1.64f), new(0f, 1.66f)
            };
            mesh.AddRound(Vector3.left * HALF, 1f, lid, 32, ToyColor.Copper);
            return mesh.Build("ClawBankLid");
        }

        public static Mesh BuildLidTrim() {
            var mesh = new ToyMeshBuilder();
            mesh.AddRound(Vector3.left * HALF, 1f, new Vector2[] { new(0f, 0.3f), new(1.25f, 0.2f), new(1.36f, -0.02f) }, 32, ToyColor.Groove);
            return mesh.Build("ClawBankLidTrim");
        }

        // Between those of the pot.
        public static Mesh BuildLidTeeth() =>
            BuildTeeth("ClawBankLidTeeth", new Vector3(-HALF, 0.02f, 0f), Quaternion.Euler(180f, 0f, 0f), 0.5f);

        public static Mesh BuildEyes() {
            var mesh = new ToyMeshBuilder();
            for (int i = 0; i < 2; i++)
                mesh.AddRound(GetEye(i), EYE, DioramaClawPanelParts.GetBall(), 20, ToyColor.PalePlate);
            return mesh.Build("ClawBankEyes");
        }

        // Flat, before the eye.
        public static Mesh BuildPupil() {
            var mesh = new ToyMeshBuilder();
            mesh.Place = Matrix4x4.TRS(Vector3.zero, Quaternion.FromToRotation(Vector3.up, Vector3.back), new Vector3(1f, 0.6f, 1f));
            mesh.AddRound(Vector3.zero, 0.27f, DioramaClawPanelParts.GetBall(), 16, ToyColor.Groove);
            return mesh.Build("ClawBankPupil");
        }

        // One of them looks at the watcher.
        private static Mesh BuildTeeth(string name, Vector3 middle, Quaternion turn, float shift) {
            var mesh = new ToyMeshBuilder { Place = Matrix4x4.TRS(middle, turn, Vector3.one) };
            var tooth = new Vector2[] { new(0.27f, 0f), new(0.25f, TOOTH * 0.4f), new(0.17f, TOOTH * 0.75f), new(0.08f, TOOTH * 0.95f), new(0f, TOOTH) };
            for (int i = 0; i < TEETH; i++) {
                float angle = (-90f + (i + shift) * 360f / TEETH) * Mathf.Deg2Rad * (turn == Quaternion.identity ? 1f : -1f);
                mesh.AddRound(new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * 1.42f, 1f, tooth, 10, ToyColor.PalePlate);
            }

            return mesh.Build(name);
        }
    }
}
