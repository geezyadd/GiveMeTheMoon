using Features.DioramaModule.Editor.Cube;
using UnityEngine;

namespace Features.DioramaModule.Editor.Claw {
    // The room inside the toy machine: one quiet dark colour with a few stars, so that the toys, the claw and the prize are
    // what is seen. In the level's axes; the sizes are the claw's area.
    public static class DioramaClawBlocks {
        public const float RIGHT = 7.8f;
        public const float LEFT = -RIGHT;
        public const float DEPTH = 5.5f;
        public const float CEILING = 14f;

        private const int STARS = 26;
        private const int SEED = 11;
        private const float LOW_LIGHT = 0.02f;
        private const float HIGH_LIGHT = 0.5f;

        public static Mesh BuildRoom() {
            var mesh = new ToyMeshBuilder();
            ToyBoard.Add(mesh, new Vector2Int(6, 4), new Vector2(RIGHT * 2f, DEPTH * 2f), ToyColor.Plate, ToyColor.Plate);
            AddWall(mesh, Vector3.forward * DEPTH, 0f, RIGHT, STARS);
            AddWall(mesh, Vector3.left * RIGHT, -90f, DEPTH, STARS / 2);
            AddWall(mesh, Vector3.right * RIGHT, 90f, DEPTH, STARS / 2);
            mesh.Place = Matrix4x4.identity;
            mesh.AddQuad(new Vector3(LEFT, CEILING, -DEPTH), new Vector3(RIGHT, CEILING, -DEPTH), new Vector3(RIGHT, CEILING, DEPTH),
                new Vector3(LEFT, CEILING, DEPTH), ToyColor.Plate, HIGH_LIGHT);
            return mesh.Build("ClawRoom");
        }

        // Darker at its foot; the stars lie on it in no order, but not on each other.
        private static void AddWall(ToyMeshBuilder mesh, Vector3 foot, float turn, float half, int stars) {
            mesh.Place = Matrix4x4.TRS(foot, Quaternion.Euler(0f, turn, 0f), Vector3.one);
            mesh.AddQuad(new Vector3(-half, 0f, 0f), new Vector3(-half, CEILING, 0f), new Vector3(half, CEILING, 0f), new Vector3(half, 0f, 0f),
                ToyColor.Plate, new Vector4(LOW_LIGHT, HIGH_LIGHT, HIGH_LIGHT, LOW_LIGHT));
            var random = new System.Random(SEED + stars);
            var places = new Vector2[stars];
            for (int i = 0; i < stars; i++) {
                places[i] = FindPlace(random, places, i, half - 0.7f);
                float radius = Mathf.Lerp(0.14f, 0.34f, (float)random.NextDouble());
                float light = Mathf.Lerp(LOW_LIGHT, HIGH_LIGHT, places[i].y / CEILING) + 0.3f;
                ToyStar.Add(mesh, places[i], radius, 0.05f, (float)random.NextDouble() * 72f, ToyColor.Plate, light);
            }
        }

        // The one of some random places that is the farthest from the others.
        private static Vector2 FindPlace(System.Random random, Vector2[] taken, int count, float half) {
            const int TRIES = 12;
            Vector2 best = Vector2.zero;
            float bestRoom = -1f;
            for (int i = 0; i < TRIES; i++) {
                var place = new Vector2(Mathf.Lerp(-half, half, (float)random.NextDouble()), Mathf.Lerp(1f, CEILING - 1.6f, (float)random.NextDouble()));
                float room = float.MaxValue;
                for (int j = 0; j < count; j++)
                    room = Mathf.Min(room, Vector2.Distance(place, taken[j]));
                if (room <= bestRoom)
                    continue;

                best = place;
                bestRoom = room;
            }

            return best;
        }
    }
}
