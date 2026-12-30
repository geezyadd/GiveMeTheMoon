using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Places {
    // Takes the rocks of a place off the clean line of its shape (pure): the line bends in long waves and every rock lies
    // somewhere beside it, but no two rocks come nearer than the least gap.
    public static class DivePlaceSpread {
        // How long a bend of the line is, metres.
        private const float WAVE_METERS = 22f;
        private const int TRIES_PER_REACH = 10;

        // The rock at the kept index stays where it is.
        public static List<DivePlaceRock> Apply(IReadOnlyList<DivePlaceRock> rocks, int keptIndex, float spread, float leastGap,
            System.Random random) {
            var placed = new List<DivePlaceRock>();
            if (keptIndex >= 0)
                placed.Add(rocks[keptIndex]);
            Vector3 phase = new(DiveFieldRandom.Range(random, 0f, 6f), DiveFieldRandom.Range(random, 0f, 6f),
                DiveFieldRandom.Range(random, 0f, 6f));
            for (int i = 0; i < rocks.Count; i++)
                if (i != keptIndex)
                    placed.Add(rocks[i].At(SpotBeside(placed, rocks[i], Bend(rocks[i].Offset, phase) * spread, spread, leastGap, random)));
            return placed;
        }

        private static Vector3 Bend(Vector3 offset, Vector3 phase) =>
            new(Mathf.Sin(offset.y / WAVE_METERS + phase.x), Mathf.Sin(offset.z / WAVE_METERS + phase.y),
                Mathf.Sin((offset.x + offset.y) / WAVE_METERS + phase.z));

        // Looks farther and farther out until there is room.
        private static Vector3 SpotBeside(List<DivePlaceRock> placed, DivePlaceRock rock, Vector3 bend, float spread, float leastGap,
            System.Random random) {
            float reach = spread;
            while (true) {
                for (int i = 0; i < TRIES_PER_REACH; i++) {
                    Vector3 spot = rock.Offset + bend + DiveFieldRandom.Direction(random) * DiveFieldRandom.Range(random, 0f, reach);
                    if (DivePlaceShapes.IsClear(placed, spot, rock.Size, leastGap))
                        return spot;
                }

                reach += 1f;
            }
        }
    }
}
