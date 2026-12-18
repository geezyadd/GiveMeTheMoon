using UnityEngine;

namespace Features.DiveModule {
    // The beat of a crystal thrown out of a broken rock: like a spring it stretches and squashes, less and less, and
    // lights up on every stretch; as it flies into the player it burns up to the full glow.
    public static class DiveCrystalBeat {
        // The glow's pulse outlives the bounce by this much, so the crystal still throbs while it waits.
        private const float GLOW_OUTLASTS_BOUNCE = 3f;

        // How much longer (above 0) or shorter (below 0) than itself the crystal is.
        public static float Stretch(float time, float most, float bouncesPerSecond, float settleSeconds) =>
            most * Mathf.Exp(-time / Mathf.Max(settleSeconds, 0.01f)) * Mathf.Cos(Turn(time, bouncesPerSecond));

        // The scale of a crystal standing along its Y: what it gains in length it loses in width, the volume stays.
        public static Vector3 Scale(float stretch) {
            float length = Mathf.Max(1f + stretch, 0.1f);
            float width = 1f / Mathf.Sqrt(length);
            return new Vector3(width, length, width);
        }

        // 0 is the crystal's own glow, 1 the brightest. Progress is how far the player has drawn it in.
        public static float Glow(float time, float progress, float bouncesPerSecond, float settleSeconds) {
            float pulse = 0.5f + 0.5f * Mathf.Cos(Turn(time, bouncesPerSecond));
            float fade = Mathf.Exp(-time / Mathf.Max(settleSeconds * GLOW_OUTLASTS_BOUNCE, 0.01f));
            return Mathf.Max(pulse * fade, Mathf.Clamp01(progress));
        }

        private static float Turn(float time, float bouncesPerSecond) =>
            2f * Mathf.PI * bouncesPerSecond * time;
    }
}
