using UnityEngine;

namespace Features.CutsceneModule {
    // The end of a cutscene: the camera glides from the shot to the player's own view.
    public static class CutsceneHandOver {
        // The shot's weight: 1 until the glide starts, 0 once it is over.
        public static float Weight(float secondsSinceStart, float glideSeconds) =>
            1f - Mathf.SmoothStep(0f, 1f, secondsSinceStart / glideSeconds);
    }
}
