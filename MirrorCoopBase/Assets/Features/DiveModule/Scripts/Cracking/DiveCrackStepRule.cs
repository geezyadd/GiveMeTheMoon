using UnityEngine;

namespace Features.DiveModule.Cracking {
    // How far cracks are open when stone gives way in steps: they stand still while the damage builds up, then jump. The steps
    // are uneven and come faster toward the break; the same seed gives the same steps on every peer.
    public static class DiveCrackStepRule {
        // Progress and the result: 0 whole, 1 broken. Rush: 1 keeps the pace even, smaller makes the last steps come faster.
        // Unevenness: how far a step can be from its place, a share of the way to its neighbour.
        public static float Shown(float progress, int steps, float unevenness, float rush, int seed) {
            if (progress <= 0f)
                return 0f;
            if (progress >= 1f || steps < 1)
                return Mathf.Clamp01(progress);

            float start = 0f;
            for (int step = 1; step <= steps; step++) {
                float next = StartOf(step, steps, unevenness, rush, seed);
                // Half a step ahead of the damage at its start, half a step behind it at its end.
                if (progress < next)
                    return (start + next) * 0.5f;
                start = next;
            }
            return 1f;
        }

        private static float StartOf(int step, int steps, float unevenness, float rush, int seed) {
            if (step >= steps)
                return 1f;

            float place = step + (Noise(seed, step) - 0.5f) * Mathf.Clamp01(unevenness);
            return Mathf.Pow(place / steps, rush);
        }

        // 0 to 1, in whole numbers so that every machine gets the same.
        private static float Noise(int seed, int step) {
            unchecked {
                uint hash = (uint)seed * 374761393u + (uint)step * 668265263u;
                hash = (hash ^ (hash >> 13)) * 1274126177u;
                return ((hash ^ (hash >> 16)) & 0xFFFF) / 65535f;
            }
        }
    }
}
