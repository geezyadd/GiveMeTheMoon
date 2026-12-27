using Features.DioramaModule.Editor.Cube;
using UnityEngine;

namespace Features.DioramaModule.Editor.Claw {
    // The inside of the toy machine: station plates like the cube's, the tower with the shelf, and at the right end the
    // booth with the prize behind a window. In the level's axes; the sizes are the claw's area.
    public static class DioramaClawBlocks {
        public const float LEFT = -7f;
        public const float SHELF_START = 4.6f;
        public const float DIVIDER = 7f;
        public const float RIGHT = 10.2f;
        public const float DEPTH = 5.5f;
        public const float NICHE_FRONT = -0.3f;
        public const float NICHE_BACK = 2.3f;
        public const float SHELF_HEIGHT = 6f;
        public const float NICHE_HEIGHT = 3.2f;
        public const float CEILING = 14f;
        public const float MIDDLE = (LEFT + RIGHT) * 0.5f;
        // Of the thick copper bars.
        public const float BAR = 0.42f;

        private const float NICHE_ROOF = SHELF_HEIGHT + NICHE_HEIGHT;
        private const float NICHE_MIDDLE = (NICHE_FRONT + NICHE_BACK) * 0.5f;
        private const float NICHE_DEPTH = NICHE_BACK - NICHE_FRONT;
        private const float THIN_BAR = 0.3f;

        public static Mesh BuildCabinet() {
            var mesh = new ToyMeshBuilder();
            float width = DIVIDER - LEFT;
            float middle = (DIVIDER + LEFT) * 0.5f;
            mesh.Place = Matrix4x4.Translate(Vector3.right * middle);
            ToyBoard.Add(mesh, new Vector2Int(5, 4), new Vector2(width, DEPTH * 2f), ToyColor.PalePlate, ToyColor.Plate);
            mesh.Place = Matrix4x4.identity;

            float half = CEILING * 0.5f;
            Wall(mesh, new Vector3(middle, half, DEPTH), Vector3.back, new Vector2Int(5, 5), new Vector2(width, CEILING));
            Wall(mesh, new Vector3(LEFT, half, 0f), Vector3.right, new Vector2Int(4, 5), new Vector2(DEPTH * 2f, CEILING));
            foreach (float x in new[] { LEFT, DIVIDER })
                Bar(mesh, new Vector3(x, 0f, DEPTH), new Vector3(x, CEILING, DEPTH), BAR);
            AddTower(mesh);
            AddBooth(mesh);
            return mesh.Build("ClawCabinet");
        }

        private static void AddTower(ToyMeshBuilder mesh) {
            float width = DIVIDER - SHELF_START;
            float middle = (DIVIDER + SHELF_START) * 0.5f;
            float half = SHELF_HEIGHT * 0.5f;
            Wall(mesh, new Vector3(SHELF_START, half, NICHE_MIDDLE), Vector3.left, new Vector2Int(1, 2), new Vector2(NICHE_DEPTH, SHELF_HEIGHT), true);
            Wall(mesh, new Vector3(middle, half, NICHE_FRONT), Vector3.back, new Vector2Int(1, 2), new Vector2(width, SHELF_HEIGHT), true);
            Wall(mesh, new Vector3(middle, half, NICHE_BACK), Vector3.forward, new Vector2Int(1, 2), new Vector2(width, SHELF_HEIGHT), true);
            foreach (float z in new[] { NICHE_FRONT, NICHE_BACK }) {
                Bar(mesh, new Vector3(SHELF_START, 0f, z), new Vector3(SHELF_START, SHELF_HEIGHT, z), THIN_BAR);
                Bar(mesh, new Vector3(SHELF_START, SHELF_HEIGHT - 0.1f, z), new Vector3(DIVIDER, SHELF_HEIGHT - 0.1f, z), THIN_BAR);
            }

            Bar(mesh, new Vector3(SHELF_START, SHELF_HEIGHT - 0.1f, NICHE_FRONT), new Vector3(SHELF_START, SHELF_HEIGHT - 0.1f, NICHE_BACK), THIN_BAR);
            mesh.Place = Matrix4x4.Translate(new Vector3((SHELF_START + RIGHT) * 0.5f, SHELF_HEIGHT, NICHE_MIDDLE));
            ToyBoard.Add(mesh, new Vector2Int(2, 1), new Vector2(RIGHT - SHELF_START, NICHE_DEPTH), ToyColor.PalePlate, ToyColor.PalePlate);
            mesh.Place = Matrix4x4.identity;
        }

        // The wall between the toys and the prize with its opening, the room of the prize, and its window to the front.
        private static void AddBooth(ToyMeshBuilder mesh) {
            float over = CEILING - NICHE_ROOF;
            float front = NICHE_FRONT + DEPTH;
            float back = DEPTH - NICHE_BACK;
            Wall(mesh, new Vector3(DIVIDER, CEILING * 0.5f, NICHE_FRONT - front * 0.5f), Vector3.left, new Vector2Int(2, 5), new Vector2(front, CEILING));
            Wall(mesh, new Vector3(DIVIDER, CEILING * 0.5f, NICHE_BACK + back * 0.5f), Vector3.left, new Vector2Int(1, 5), new Vector2(back, CEILING));
            Wall(mesh, new Vector3(DIVIDER, NICHE_ROOF + over * 0.5f, NICHE_MIDDLE), Vector3.left, new Vector2Int(1, 2), new Vector2(NICHE_DEPTH, over));
            foreach (float z in new[] { NICHE_FRONT, NICHE_BACK })
                Bar(mesh, new Vector3(DIVIDER, SHELF_HEIGHT, z), new Vector3(DIVIDER, NICHE_ROOF, z), THIN_BAR);
            Bar(mesh, new Vector3(DIVIDER, NICHE_ROOF, NICHE_FRONT), new Vector3(DIVIDER, NICHE_ROOF, NICHE_BACK), THIN_BAR);

            float width = RIGHT - DIVIDER;
            float middle = (RIGHT + DIVIDER) * 0.5f;
            float height = SHELF_HEIGHT + NICHE_HEIGHT * 0.5f;
            Wall(mesh, new Vector3(middle, height, NICHE_BACK), Vector3.back, new Vector2Int(2, 2), new Vector2(width, NICHE_HEIGHT));
            // The passage from the window to the prize.
            float length = NICHE_BACK + DEPTH;
            float along = (NICHE_BACK - DEPTH) * 0.5f;
            Wall(mesh, new Vector3(RIGHT, height, along), Vector3.left, new Vector2Int(3, 2), new Vector2(length, NICHE_HEIGHT));
            Wall(mesh, new Vector3(DIVIDER + 0.3f, height, NICHE_FRONT - front * 0.5f), Vector3.right, new Vector2Int(2, 2), new Vector2(front, NICHE_HEIGHT));
            mesh.Place = Matrix4x4.TRS(new Vector3(middle, NICHE_ROOF, along), Quaternion.Euler(180f, 0f, 0f), Vector3.one);
            ToyBoard.Add(mesh, new Vector2Int(2, 3), new Vector2(width, length), ToyColor.Plate, ToyColor.Plate);
            mesh.Place = Matrix4x4.Translate(new Vector3(middle, SHELF_HEIGHT, NICHE_FRONT - front * 0.5f));
            ToyBoard.Add(mesh, new Vector2Int(2, 2), new Vector2(width, front), ToyColor.Plate, ToyColor.Plate);
            mesh.Place = Matrix4x4.identity;
        }

        private static void Wall(ToyMeshBuilder mesh, Vector3 middle, Vector3 normal, Vector2Int count, Vector2 size, bool isOpenAbove = false) =>
            ToyBoard.AddWall(mesh, middle, normal, count, size, ToyColor.Plate, isOpenAbove);

        private static void Bar(ToyMeshBuilder mesh, Vector3 from, Vector3 to, float width) =>
            ToyBeam.Add(mesh, from, to, width, ToyColor.Copper);
    }
}
