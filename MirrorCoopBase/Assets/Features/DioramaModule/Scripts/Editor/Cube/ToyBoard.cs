using UnityEngine;

namespace Features.DioramaModule.Editor.Cube {
    // The plates of the toy station: rows of them with bevels and a panel let in, dark grooves between them.
    public static class ToyBoard {
        private const float GROOVE = 0.09f;
        private const float GROOVE_DEPTH = 0.14f;
        private const float BEVEL = 0.12f;

        private static readonly Vector3[] SIDES = { Vector3.right, Vector3.forward, Vector3.left, Vector3.back };

        // In the plane of the origin, looking along its up; the grooves go under it. The two colours alternate.
        public static void Add(ToyMeshBuilder mesh, Vector2Int count, Vector2 size, ToyColor first, ToyColor second) {
            var half = new Vector3(size.x * 0.5f, 0f, size.y * 0.5f);
            var cell = new Vector3(size.x / count.x, 0f, size.y / count.y);
            AddRectangle(mesh, Vector3.down * GROOVE_DEPTH, half, ToyColor.Groove, 0.5f);
            for (int y = 0; y < count.y; y++)
                for (int x = 0; x < count.x; x++) {
                    var middle = new Vector3((x + 0.5f) * cell.x - half.x, 0f, (y + 0.5f) * cell.z - half.z);
                    var plate = new Vector3(cell.x * 0.5f - GROOVE, 0f, cell.z * 0.5f - GROOVE);
                    AddPlate(mesh, middle, plate, (x + y) % 2 == 0 ? first : second);
                }
        }

        // A wall of plates of one colour: its middle, where it looks, its width and height.
        // Its back goes on into the walls it meets, or the sky shows between them; not above one that ends in the open.
        public static void AddWall(ToyMeshBuilder mesh, Vector3 middle, Vector3 normal, Vector2Int count, Vector2 size, ToyColor color,
            bool isOpenAbove = false) {
            mesh.Place = Matrix4x4.TRS(middle, Quaternion.LookRotation(Vector3.up, normal), Vector3.one);
            Add(mesh, count, size, color, color);
            float above = isOpenAbove ? 0f : GROOVE_DEPTH;
            var half = new Vector3(size.x * 0.5f + GROOVE_DEPTH, 0f, (size.y + GROOVE_DEPTH + above) * 0.5f);
            AddRectangle(mesh, new Vector3(0f, -GROOVE_DEPTH - 0.004f, (above - GROOVE_DEPTH) * 0.5f), half, ToyColor.Groove, 0.5f);
            mesh.Place = Matrix4x4.identity;
        }

        private static void AddPlate(ToyMeshBuilder mesh, Vector3 middle, Vector3 half, ToyColor color) {
            Vector3 inner = Shrink(half, BEVEL);
            AddRectangle(mesh, middle, inner, color, 0.75f);
            foreach (Vector3 side in SIDES) {
                Vector3 right = Vector3.Cross(side, Vector3.up);
                Vector3 low = middle + Vector3.down * GROOVE_DEPTH;
                mesh.AddQuad(low + Vector3.Scale(side - right, half), middle + Vector3.Scale(side - right, inner),
                    middle + Vector3.Scale(side + right, inner), low + Vector3.Scale(side + right, half), color,
                    new Vector4(0.3f, 1f, 1f, 0.3f));
            }

            // A panel let into the plate.
            AddRectangle(mesh, middle + Vector3.up * 0.004f, Shrink(inner, Mathf.Min(inner.x, inner.z) * 0.28f), color, 0.55f);
        }

        private static Vector3 Shrink(Vector3 half, float by) =>
            new(half.x - by, 0f, half.z - by);

        private static void AddRectangle(ToyMeshBuilder mesh, Vector3 middle, Vector3 half, ToyColor color, float light) =>
            mesh.AddQuad(middle + new Vector3(-half.x, 0f, -half.z), middle + new Vector3(-half.x, 0f, half.z),
                middle + new Vector3(half.x, 0f, half.z), middle + new Vector3(half.x, 0f, -half.z), color, light);
    }
}
