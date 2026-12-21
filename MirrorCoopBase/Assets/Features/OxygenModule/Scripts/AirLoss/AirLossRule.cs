using UnityEngine;

namespace Features.OxygenModule.Scripts {
    // How the local player's view goes dark with the last of the air: the edges close in, and with no air left
    // everything fades with the health, black a moment after the death. 0 is the normal view, 1 the darkest.
    public static class AirLossRule {
        public static float Edges(float oxygen, float darkenFromSeconds) =>
            Mathf.Clamp01(1f - oxygen / Mathf.Max(darkenFromSeconds, 0.01f));

        // Fainted: ever darker toward the end, never fully black, so a crewmate coming is seen.
        public static float FaintBlackout(float faintedSeconds, float faintSeconds, float start, float end) =>
            Mathf.Lerp(start, end, faintedSeconds / Mathf.Max(faintSeconds, 0.01f));

        public static float Blackout(float oxygen, float healthShare, float mostAlive, bool isBlackedOut) {
            if (isBlackedOut)
                return 1f;

            return OxygenRule.IsEmpty(oxygen) ? Mathf.Clamp01(1f - healthShare) * mostAlive : 0f;
        }
    }
}
