using UnityEngine;

namespace Features.DioramaModule.Editor.Cube {
    // A square bar with its corners cut off: the copper edges of what stands by itself.
    public static class ToyBeam {
        private const int CORNERS = 8;

        public static void Add(ToyMeshBuilder mesh, Vector3 from, Vector3 to, float width, ToyColor color) =>
            Add(mesh, from, to, width, width, color);

        // Thicker at one end.
        public static void Add(ToyMeshBuilder mesh, Vector3 from, Vector3 to, float fromWidth, float toWidth, ToyColor color) {
            Vector3 along = (to - from).normalized;
            Vector3 hint = Mathf.Abs(along.y) > 0.9f ? Vector3.forward : Vector3.up;
            Quaternion turn = Quaternion.LookRotation(along, hint);
            for (int i = 0; i < CORNERS; i++) {
                Vector3 a = turn * GetCorner(i);
                Vector3 b = turn * GetCorner(i + 1);
                Vector3 outward = (a + b).normalized;
                // The cuts catch the light.
                float light = i % 2 == 0 ? 1f : 0.7f + outward.y * 0.2f;
                mesh.AddQuad(from + a * fromWidth, from + b * fromWidth, to + b * toWidth, to + a * toWidth, color, light);
            }

            AddCap(mesh, from, turn, fromWidth, color, false);
            AddCap(mesh, to, turn, toWidth, color, true);
        }

        private static void AddCap(ToyMeshBuilder mesh, Vector3 middle, Quaternion turn, float width, ToyColor color, bool isEnd) {
            Vector3 GetPoint(int i) => middle + turn * GetCorner(isEnd ? i : CORNERS - i) * width;
            for (int i = 1; i + 2 < CORNERS; i += 2)
                mesh.AddQuad(GetPoint(0), GetPoint(i), GetPoint(i + 1), GetPoint(i + 2), color, 0.8f);
        }

        // Of a bar one metre wide, along the blue axis; even ones begin a cut.
        private static Vector3 GetCorner(int index) {
            const float cut = 0.28f;
            float angle = index / 2 * 90f;
            Vector3 corner = index % 2 == 0 ? new Vector3(0.5f, 0.5f - cut, 0f) : new Vector3(0.5f - cut, 0.5f, 0f);
            return Quaternion.Euler(0f, 0f, angle) * corner;
        }
    }
}
