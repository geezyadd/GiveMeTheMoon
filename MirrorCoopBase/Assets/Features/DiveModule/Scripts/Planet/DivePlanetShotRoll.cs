using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace Features.DiveModule.Planet {
    // Rolls the explosions of the planet's blast from its bursts, in the order they go off.
    public static class DivePlanetShotRoll {
        public static List<DivePlanetShot> Roll(IReadOnlyList<DivePlanetBurst> bursts, Vector3 toViewer, float gapDegrees, Random random) {
            List<DivePlanetShot> shots = new();
            foreach (DivePlanetBurst burst in bursts)
                foreach (Vector3 up in DivePlanetBlastLayout.Directions(burst.Count, toViewer, burst.MaxDegrees, gapDegrees, random))
                    shots.Add(new DivePlanetShot(burst.Effect, burst.Scale, Between(burst.Delay, random), up * Between(burst.Depth, random), up));

            shots.Sort((first, second) => first.Delay.CompareTo(second.Delay));
            return shots;
        }

        private static float Between(Vector2 range, Random random) =>
            Mathf.Lerp(range.x, range.y, (float)random.NextDouble());
    }
}
