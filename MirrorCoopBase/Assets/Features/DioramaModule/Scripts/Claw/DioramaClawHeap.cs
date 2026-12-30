using System.Collections.Generic;
using UnityEngine;

namespace Features.DioramaModule.Claw {
    // What lies on what: the toys as boxes, their places are the middles of their feet. In the level's axes.
    public static class DioramaClawHeap {
        private const float SLACK = 0.05f;

        public readonly struct Box {
            public readonly Vector3 Place;
            public readonly Vector2 HalfSize;
            public readonly float Height;

            public float Top => Place.y + Height;

            public Box(Vector3 place, Vector2 halfSize, float height) {
                Place = place;
                HalfSize = halfSize;
                Height = height;
            }

            public bool Covers(Vector2 spot, float margin = 0f) =>
                Mathf.Abs(spot.x - Place.x) <= HalfSize.x + margin && Mathf.Abs(spot.y - Place.z) <= HalfSize.y + margin;

            public bool Overlaps(Vector2 spot, Vector2 halfSize) =>
                Mathf.Abs(spot.x - Place.x) < HalfSize.x + halfSize.x - SLACK
                && Mathf.Abs(spot.y - Place.z) < HalfSize.y + halfSize.y - SLACK;
        }

        // The highest toy at a spot, or -1.
        public static int FindTop(IReadOnlyList<Box> boxes, Vector2 spot, int skipped) {
            int found = -1;
            for (int i = 0; i < boxes.Count; i++)
                if (i != skipped && boxes[i].Covers(spot) && (found < 0 || boxes[i].Top > boxes[found].Top))
                    found = i;

            return found;
        }

        // How high a toy's feet end up when it falls from that height; the one in the claw is skipped.
        public static float GetRest(IReadOnlyList<Box> boxes, int toy, Vector2 spot, float from, int skipped) {
            float rest = 0f;
            for (int i = 0; i < boxes.Count; i++)
                if (i != toy && i != skipped && boxes[i].Top <= from + SLACK && boxes[i].Overlaps(spot, boxes[toy].HalfSize))
                    rest = Mathf.Max(rest, boxes[i].Top);

            return rest;
        }
    }
}
