using System.Collections.Generic;
using Features.DioramaModule.Editor.Cube;
using UnityEngine;

namespace Features.DioramaModule.Editor.Claw {
    // The round body of the toy machine, one soft shape round its window: the copper rim, the bulbs, the star over the
    // window and the feet. Its lower edge hides the floor from the watcher, its upper one the end of the claw's cable.
    public static class DioramaClawShell {
        public const int BULB_GROUPS = 3;

        private const float FACE = -DioramaClawBlocks.DEPTH;
        private const float LOW = -3.4f;
        private const float HIGH = 16.4f;
        private const float RIM = 0.26f;
        private const int RIM_SIDES = 10;
        private const int BULBS = 48;

        // From the window (0) to the outer edge (1), and how far in front of the room (minus) or beside it.
        private static readonly Vector2[] PROFILE = {
            new(0f, 0.05f), new(0f, -0.3f), new(0.05f, -0.7f), new(0.18f, -1f), new(0.4f, -1.15f), new(0.65f, -1.1f), new(0.85f, -0.75f),
            new(0.96f, -0.2f), new(1f, 0.7f), new(1f, 4f), new(1f, 9f), new(0.97f, 11.4f)
        };

        private static readonly ToyOutline WINDOW = new(Rect.MinMaxRect(-7.2f, 1.5f, 7.2f, 12.7f), 1.5f, 2.4f);
        private static readonly ToyOutline OUTER = new(Rect.MinMaxRect(-9.5f, LOW, 9.5f, HIGH), 3.4f, 5.8f);

        public static Mesh Build() {
            var mesh = new ToyMeshBuilder();
            AddBody(mesh);
            AddInside(mesh);
            AddRim(mesh);
            mesh.Place = Matrix4x4.Translate(new Vector3(0f, 14.95f, FACE - 1f));
            ToyStar.Add(mesh, Vector2.zero, 1f, 0.45f, 0f, ToyColor.Copper, 1f);
            mesh.Place = Matrix4x4.identity;
            var foot = new Vector2[] { new(0f, 0f), new(1.1f, 0f), new(1.25f, 0.2f), new(1.1f, 0.6f), new(0.8f, 1.1f), new(0.8f, 1.9f) };
            foreach (float x in new[] { -5.6f, 5.6f })
                foreach (float z in new[] { -4f, 3.6f })
                    mesh.AddRound(new Vector3(x, LOW - 1.1f, z), 1f, foot, 16, ToyColor.Copper);
            return mesh.Build("ClawShell");
        }

        // Every third one is of one group: they light up in turns.
        public static Mesh BuildBulbs(int group) {
            var line = new ToyOutline(Rect.MinMaxRect(-7.95f, 0.75f, 7.95f, 13.45f), 2.1f, 3f);
            var dome = new Vector2[] { new(0.22f, 0f), new(0.2f, 0.12f), new(0.13f, 0.21f), new(0f, 0.25f) };
            List<Vector2> places = line.Spread(BULBS);
            var mesh = new ToyMeshBuilder();
            for (int i = group; i < places.Count; i += BULB_GROUPS) {
                mesh.Place = Matrix4x4.TRS(new Vector3(places[i].x, places[i].y, FACE - 0.98f), Quaternion.FromToRotation(Vector3.up, Vector3.back), Vector3.one);
                mesh.AddRound(Vector3.zero, 1f, dome, 12, ToyColor.Sign);
            }

            return mesh.Build($"ClawBulbs{group}");
        }

        private static void AddBody(ToyMeshBuilder mesh) {
            var skin = new Vector3[PROFILE.Length, WINDOW.Points.Count];
            for (int row = 0; row < PROFILE.Length; row++)
                for (int i = 0; i < WINDOW.Points.Count; i++) {
                    Vector2 point = Vector2.LerpUnclamped(WINDOW.Points[i], OUTER.Points[i], PROFILE[row].x);
                    skin[row, i] = new Vector3(point.x, point.y, FACE + PROFILE[row].y);
                }

            mesh.AddSurface(skin, ToyColor.PalePlate, LOW - 4f, HIGH);
        }

        // What the runner sees of it from the room.
        private static void AddInside(ToyMeshBuilder mesh) {
            var skin = new Vector3[2, WINDOW.Points.Count];
            for (int i = 0; i < WINDOW.Points.Count; i++) {
                skin[0, i] = new Vector3(OUTER.Points[i].x, OUTER.Points[i].y, FACE + 0.05f);
                skin[1, i] = new Vector3(WINDOW.Points[i].x, WINDOW.Points[i].y, FACE + 0.05f);
            }

            mesh.AddSurface(skin, ToyColor.Plate, -2f, 30f);
        }

        private static void AddRim(ToyMeshBuilder mesh) {
            var skin = new Vector3[RIM_SIDES + 1, WINDOW.Points.Count];
            for (int side = 0; side <= RIM_SIDES; side++) {
                float angle = side * 2f * Mathf.PI / RIM_SIDES;
                for (int i = 0; i < WINDOW.Points.Count; i++) {
                    Vector3 offset = (Vector3)WINDOW.Outward[i] * Mathf.Cos(angle) + Vector3.forward * Mathf.Sin(angle);
                    skin[side, i] = new Vector3(WINDOW.Points[i].x, WINDOW.Points[i].y, FACE - 0.55f) + offset * RIM;
                }
            }

            mesh.AddSurface(skin, ToyColor.Copper, -10f, 9f);
        }
    }
}
