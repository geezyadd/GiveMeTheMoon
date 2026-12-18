using UnityEngine;

namespace Features.DiveModule {
    // The way of a crystal out of a broken rock: thrown out, it slows down, then backs off a little, as if winding up,
    // and the player draws it in ever faster. The two are blended, so the way is one smooth curve and always ends in the player, moving or not.
    public static class DiveCrystalPath {
        // How far it backs off: at 1.2 about 6% of the way to the player.
        private const float WIND_UP = 1.2f;

        // Where the throw alone takes the crystal: it loses its speed over about `slowdownSeconds`.
        public static Vector3 Thrown(Vector3 origin, Vector3 velocity, float slowdownSeconds, float time) =>
            slowdownSeconds <= 0f
                ? origin
                : origin + velocity * (slowdownSeconds * (1f - Mathf.Exp(-time / slowdownSeconds)));

        // How far the player has drawn the crystal in: 0 is not at all, 1 is in the player.
        public static float Progress(float time, float holdSeconds, float flySeconds) =>
            Mathf.Clamp01((time - holdSeconds) / Mathf.Max(flySeconds, 0.01f));

        public static Vector3 Position(Vector3 thrown, Vector3 target, float progress) =>
            Vector3.LerpUnclamped(thrown, target, progress * progress * ((WIND_UP + 1f) * progress - WIND_UP));
    }
}
