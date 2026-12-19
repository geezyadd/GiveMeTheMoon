using UnityEngine;

namespace Features.ExplosionModule.Darkness {
    // How dark it is round a huge explosion and how bright its own light burns, by the seconds since it went off.
    public static class ExplosionDarknessRule {
        // 1 while the dark holds, then easing to 0.
        public static float Weight(float seconds, float holdSeconds, float fadeSeconds) =>
            seconds <= holdSeconds
                ? 1f
                : 1f - Mathf.SmoothStep(0f, 1f, (seconds - holdSeconds) / Mathf.Max(fadeSeconds, 0.01f));

        // 1 at the blast, falling fast at first, 0 once the dark is over.
        public static float Light(float seconds, float holdSeconds, float fadeSeconds) {
            float left = Mathf.Clamp01(1f - seconds / Mathf.Max(holdSeconds + fadeSeconds, 0.01f));
            return left * left * left;
        }

        // 1 at the blast, 0 after whiteSeconds: the moment it blinds the eye.
        public static float White(float seconds, float whiteSeconds) =>
            Mathf.Clamp01(1f - seconds / Mathf.Max(whiteSeconds, 0.01f));
    }
}
