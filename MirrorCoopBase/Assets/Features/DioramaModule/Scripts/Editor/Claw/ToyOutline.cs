using System.Collections.Generic;
using UnityEngine;

namespace Features.DioramaModule.Editor.Claw {
    // A box with round corners as a closed line, from its lower right corner up and round as the watcher sees it. Two of them
    // have the same count of points, so a skin can be drawn between them.
    public sealed class ToyOutline {
        private const int CORNER_STEPS = 12;

        public readonly List<Vector2> Points = new();
        // Straight away from the line, for each point.
        public readonly List<Vector2> Outward = new();

        public ToyOutline(Rect box, float lowRadius, float highRadius) {
            AddCorner(new Vector2(box.xMax - lowRadius, box.yMin + lowRadius), lowRadius, -90f);
            AddCorner(new Vector2(box.xMax - highRadius, box.yMax - highRadius), highRadius, 0f);
            AddCorner(new Vector2(box.xMin + highRadius, box.yMax - highRadius), highRadius, 90f);
            AddCorner(new Vector2(box.xMin + lowRadius, box.yMin + lowRadius), lowRadius, 180f);
            Points.Add(Points[0]);
            Outward.Add(Outward[0]);
        }

        // Points at equal distances along it.
        public List<Vector2> Spread(int count) {
            float length = 0f;
            for (int i = 1; i < Points.Count; i++)
                length += Vector2.Distance(Points[i - 1], Points[i]);

            var spread = new List<Vector2>();
            float passed = 0f;
            for (int i = 1; i < Points.Count; i++) {
                float part = Vector2.Distance(Points[i - 1], Points[i]);
                while (spread.Count < count && spread.Count * length / count < passed + part)
                    spread.Add(Vector2.Lerp(Points[i - 1], Points[i], (spread.Count * length / count - passed) / part));
                passed += part;
            }

            return spread;
        }

        private void AddCorner(Vector2 middle, float radius, float from) {
            for (int i = 0; i <= CORNER_STEPS; i++) {
                float angle = (from + 90f * i / CORNER_STEPS) * Mathf.Deg2Rad;
                var outward = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                Points.Add(middle + outward * radius);
                Outward.Add(outward);
            }
        }
    }
}
