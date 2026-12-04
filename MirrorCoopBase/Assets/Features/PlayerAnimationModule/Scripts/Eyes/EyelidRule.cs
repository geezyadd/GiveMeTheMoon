using UnityEngine;

namespace Features.PlayerAnimationModule.Eyes {
    // The eyelids' timing, pure.
    public static class EyelidRule {
        // Another pose than the current one, from a roll in [0, 1); the current one only when it is the only one.
        public static int PickNext(int current, int count, float roll) {
            if (count <= 1)
                return 0;

            if (current < 0 || current >= count)
                return Mathf.Min((int)(roll * count), count - 1);

            int offset = 1 + Mathf.Min((int)(roll * (count - 1)), count - 2);
            return (current + offset) % count;
        }

        // How closed a blink is (0 open, 1 shut) this long after it started: it shuts in closeSeconds, stays shut
        // for holdSeconds and opens in openSeconds; 0 before and after.
        public static float BlinkWeight(float elapsed, float closeSeconds, float holdSeconds, float openSeconds) {
            if (elapsed <= 0f)
                return 0f;

            if (elapsed < closeSeconds)
                return elapsed / closeSeconds;

            elapsed -= closeSeconds;
            if (elapsed <= holdSeconds)
                return 1f;

            elapsed -= holdSeconds;
            if (openSeconds <= 0f || elapsed >= openSeconds)
                return 0f;

            return 1f - elapsed / openSeconds;
        }

        public static bool BlinkOver(float elapsed, float closeSeconds, float holdSeconds, float openSeconds) =>
            elapsed >= closeSeconds + holdSeconds + openSeconds;
    }
}
