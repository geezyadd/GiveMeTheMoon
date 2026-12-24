using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Places {
    // Where the rocks of a place stand (pure): each shape keeps the gap between any two rocks, edge to edge.
    public static class DivePlaceShapes {
        private const float BOW_DEGREES = 130f;
        // How steeply a spiral climbs out of its plane for every metre outward.
        private const float SPIRAL_CLIMB = 0.4f;
        private const int TRIES_PER_SHELL = 12;
        private const float SHELL_STEP = 1f;

        public static List<DivePlaceRock> Heap(DivePlaceRock? big, IReadOnlyList<DivePlaceRock> others, float gap,
            System.Random random) {
            List<DivePlaceRock> placed = StartWith(big);
            float reach = 0f;
            foreach (DivePlaceRock rock in others)
                placed.Add(rock.At(FreeSpot(placed, rock.Size, gap, ref reach, random)));
            return placed;
        }

        public static List<DivePlaceRock> Bow(DivePlaceRock? big, IReadOnlyList<DivePlaceRock> others, float gap) {
            var line = new List<DivePlaceRock>(others);
            if (big.HasValue)
                line.Add(big.Value);
            float length = 0f;
            for (int i = 1; i < line.Count; i++)
                length += Step(line[i - 1], line[i], gap);
            float radius = Mathf.Max(length / (BOW_DEGREES * Mathf.Deg2Rad), 1f);
            float angle = 0f;
            for (int i = 0; i < line.Count; i++) {
                if (i > 0)
                    angle += AngleOf(Step(line[i - 1], line[i], gap), radius);
                line[i] = line[i].At(OnCircle(angle) * radius);
            }

            return line;
        }

        public static List<DivePlaceRock> Ring(DivePlaceRock? big, IReadOnlyList<DivePlaceRock> others, float gap) {
            List<DivePlaceRock> placed = StartWith(big);
            float round = 0f;
            for (int i = 0; i < others.Count; i++)
                round += Step(others[i], others[(i + 1) % others.Count], gap);
            // A little wider than the steps need: a step goes straight, the circle bends.
            float radius = Mathf.Max(round * 1.1f / (Mathf.PI * 2f), FirstRadius(big, others, gap));
            float angle = 0f;
            for (int i = 0; i < others.Count; i++) {
                placed.Add(others[i].At(OnCircle(angle) * radius));
                angle += Step(others[i], others[(i + 1) % others.Count], gap) / round * Mathf.PI * 2f;
            }

            return placed;
        }

        public static List<DivePlaceRock> Spiral(DivePlaceRock? big, IReadOnlyList<DivePlaceRock> others, float gap) {
            List<DivePlaceRock> placed = StartWith(big);
            float start = FirstRadius(big, others, gap);
            float wayPerTurn = WidestOf(others) + gap;
            float angle = 0f;
            for (int i = 0; i < others.Count; i++) {
                float radius = start + wayPerTurn * angle / (Mathf.PI * 2f);
                if (i > 0)
                    angle += AngleOf(Step(others[i - 1], others[i], gap), radius);
                radius = start + wayPerTurn * angle / (Mathf.PI * 2f);
                placed.Add(others[i].At(OnCircle(angle) * radius + Vector3.forward * ((radius - start) * SPIRAL_CLIMB)));
            }

            return placed;
        }

        private static List<DivePlaceRock> StartWith(DivePlaceRock? big) {
            var rocks = new List<DivePlaceRock>();
            if (big.HasValue)
                rocks.Add(big.Value);
            return rocks;
        }

        // The heap grows outward: a rock that finds no room looks a step farther out.
        private static Vector3 FreeSpot(List<DivePlaceRock> placed, float size, float gap, ref float reach,
            System.Random random) {
            while (true) {
                for (int i = 0; i < TRIES_PER_SHELL; i++) {
                    Vector3 spot = DiveFieldRandom.Direction(random) * DiveFieldRandom.Range(random, reach * 0.6f, reach);
                    if (IsClear(placed, spot, size, gap))
                        return spot;
                }

                reach += SHELL_STEP;
            }
        }

        public static bool IsClear(List<DivePlaceRock> placed, Vector3 spot, float size, float gap) {
            foreach (DivePlaceRock other in placed) {
                float least = (size + other.Size) * 0.5f + gap;
                if ((other.Offset - spot).sqrMagnitude < least * least)
                    return false;
            }

            return true;
        }

        // The nearest circle round the big rock every other one has room on.
        private static float FirstRadius(DivePlaceRock? big, IReadOnlyList<DivePlaceRock> others, float gap) =>
            ((big.HasValue ? big.Value.Size : 0f) + WidestOf(others)) * 0.5f + gap;

        private static float WidestOf(IReadOnlyList<DivePlaceRock> rocks) {
            float widest = 0f;
            foreach (DivePlaceRock rock in rocks)
                widest = Mathf.Max(widest, rock.Size);
            return widest;
        }

        private static float Step(DivePlaceRock from, DivePlaceRock to, float gap) =>
            (from.Size + to.Size) * 0.5f + gap;

        // The turn round a circle that moves a point straight by the step.
        private static float AngleOf(float step, float radius) =>
            2f * Mathf.Asin(Mathf.Clamp01(step * 0.5f / radius));

        private static Vector3 OnCircle(float angle) =>
            new(Mathf.Cos(angle), Mathf.Sin(angle), 0f);
    }
}
