using Features.DioramaModule.Editor.Cube;
using UnityEngine;

namespace Features.DioramaModule.Editor.Claw {
    // A five-pointed star that stands out of a wall, on the plane of the builder's place, along its blue axis backwards.
    public static class ToyStar {
        private const int CORNERS = 10;
        private const float INNER_SHARE = 0.5f;

        public static void Add(ToyMeshBuilder mesh, Vector2 middle, float radius, float height, float turn, ToyColor color, float light) {
            var tip = new Vector3(middle.x, middle.y, -height);
            for (int i = 0; i < CORNERS; i++) {
                Vector3 from = GetCorner(middle, radius, turn, i);
                Vector3 to = GetCorner(middle, radius, turn, i + 1);
                // Every other facet is a little darker, or it would be flat in the machine's soft light.
                mesh.AddQuad(tip, to, from, tip, color, i % 2 == 0 ? light : light * 0.75f);
            }
        }

        private static Vector3 GetCorner(Vector2 middle, float radius, float turn, int index) {
            float angle = (90f + turn + index * 360f / CORNERS) * Mathf.Deg2Rad;
            float reach = index % 2 == 0 ? radius : radius * INNER_SHARE;
            return new Vector3(middle.x + Mathf.Cos(angle) * reach, middle.y + Mathf.Sin(angle) * reach, 0f);
        }
    }
}
