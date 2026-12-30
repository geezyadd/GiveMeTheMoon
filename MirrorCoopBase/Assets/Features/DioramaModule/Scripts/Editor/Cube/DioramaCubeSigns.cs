using UnityEngine;

namespace Features.DioramaModule.Editor.Cube {
    // The signs the watching player sees.
    public static class DioramaCubeSigns {
        // Points along the blue axis, lies flat.
        public static Mesh BuildArrow() {
            var mesh = new ToyMeshBuilder();
            AddPrism(mesh, new Vector2(-0.35f, -1.2f), new Vector2(-0.35f, 0.2f), new Vector2(0.35f, 0.2f), new Vector2(0.35f, -1.2f));
            AddPrism(mesh, new Vector2(-1f, 0.2f), new Vector2(-0.02f, 1.3f), new Vector2(0.02f, 1.3f), new Vector2(1f, 0.2f));
            return mesh.Build("CubeArrow");
        }

        // Points down, its tip at the origin.
        public static Mesh BuildDrop() {
            var mesh = new ToyMeshBuilder();
            var profile = new Vector2[] { new(0f, 0f), new(0.55f, 0.85f), new(0.5f, 1.05f), new(0f, 1.15f) };
            mesh.AddRound(Vector3.zero, 1f, profile, 12, ToyColor.Sign);
            return mesh.Build("CubeDrop");
        }

        private static void AddPrism(ToyMeshBuilder mesh, params Vector2[] outline) {
            const float half = 0.16f;
            Vector3 GetPoint(int i, float y) => new(outline[i % 4].x, y, outline[i % 4].y);
            mesh.AddQuad(GetPoint(0, half), GetPoint(1, half), GetPoint(2, half), GetPoint(3, half), ToyColor.Sign, 0.8f);
            mesh.AddQuad(GetPoint(3, -half), GetPoint(2, -half), GetPoint(1, -half), GetPoint(0, -half), ToyColor.Sign, 0.2f);
            for (int i = 0; i < 4; i++)
                mesh.AddQuad(GetPoint(i, -half), GetPoint(i, half), GetPoint(i + 1, half), GetPoint(i + 1, -half), ToyColor.Sign, 0.3f);
        }
    }
}
