using UnityEngine;
using Random = System.Random;

namespace Features.DiveModule.Planet {
    // Where the blasts go off on the planet: at random over the side that is seen, with a small gap between any two.
    public static class DivePlanetBlastLayout {
        // Random points tried for one blast before the best of them is taken without the whole gap.
        private const int TRIES = 24;

        // Directions from the planet's centre, in the order they go off; maxDegrees is from the line to the viewer.
        public static Vector3[] Directions(int count, Vector3 toViewer, float maxDegrees, float gapDegrees, Random random) {
            Vector3[] directions = new Vector3[count];
            for (int i = 0; i < count; i++)
                directions[i] = PickNext(directions, i, toViewer, maxDegrees, gapDegrees, random);

            return directions;
        }

        private static Vector3 PickNext(Vector3[] directions, int taken, Vector3 toViewer, float maxDegrees, float gapDegrees, Random random) {
            Vector3 best = toViewer.normalized;
            float bestGap = -1f;
            for (int i = 0; i < TRIES && bestGap < gapDegrees; i++) {
                Vector3 candidate = RandomOnSeenSide(toViewer, maxDegrees, random);
                float gap = NearestGap(directions, taken, candidate);
                if (gap <= bestGap)
                    continue;

                best = candidate;
                bestGap = gap;
            }

            return best;
        }

        private static float NearestGap(Vector3[] directions, int taken, Vector3 candidate) {
            float nearest = 180f;
            for (int i = 0; i < taken; i++)
                nearest = Mathf.Min(nearest, Vector3.Angle(directions[i], candidate));

            return nearest;
        }

        // Even over the area of the cap, so they do not crowd in its middle.
        private static Vector3 RandomOnSeenSide(Vector3 toViewer, float maxDegrees, Random random) {
            float height = Mathf.Lerp(Mathf.Cos(maxDegrees * Mathf.Deg2Rad), 1f, (float)random.NextDouble());
            float turn = (float)random.NextDouble() * 2f * Mathf.PI;
            float side = Mathf.Sqrt(Mathf.Max(0f, 1f - height * height));
            Vector3 onCap = new(Mathf.Cos(turn) * side, Mathf.Sin(turn) * side, height);
            return Quaternion.LookRotation(toViewer) * onCap;
        }
    }
}
