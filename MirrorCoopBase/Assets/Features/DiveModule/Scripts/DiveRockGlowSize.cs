using UnityEngine;

namespace Features.DiveModule {
    // How big a rock's glow (its light shafts' length, its inner light's reach) is against the rock: full up to the reference
    // size, a smaller and smaller share of a bigger rock. Falloff 0 keeps the share, 1 keeps the glow's metres the same
    // on every bigger rock, above 1 the glow of a bigger rock is smaller in metres too.
    public static class DiveRockGlowSize {
        public static float Share(float rockSize, float referenceSize, float falloff) =>
            rockSize <= referenceSize ? 1f : Mathf.Pow(referenceSize / rockSize, falloff);

        // The loudest a rock's shine sound gets: the bigger the rock the louder, from leastVolume up to 1 at fullSize.
        public static float LoudestShine(float rockSize, float fullSize, float leastVolume) =>
            Mathf.Lerp(leastVolume, 1f, rockSize / Mathf.Max(fullSize, 0.01f));
    }
}
