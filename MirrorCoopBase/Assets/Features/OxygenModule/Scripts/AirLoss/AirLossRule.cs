using UnityEngine;

namespace Features.OxygenModule.Scripts {
    // How the local player's view goes dark with the last of the air: the edges close in, and with no air left
    // everything fades over the last seconds the player holds on, black a moment after the death. 0 is the normal view, 1 the darkest.
    public static class AirLossRule {
        // Seen at once as the air gets low (lowEdges), then ever darker down to no air.
        public static float Edges(float share, float lowShare, float lowEdges) =>
            share >= lowShare ? 0f : Mathf.Lerp(1f, lowEdges, share / lowShare);

        // Quiet as the edges appear, full with no air left.
        public static float HeartVolume(float edges, float lowEdges, float startVolume) =>
            edges <= 0f ? 0f : Mathf.Lerp(startVolume, 1f, (edges - lowEdges) / Mathf.Max(1f - lowEdges, 0.01f));

        // Fainted: ever darker toward the end, never fully black, so a crewmate coming is seen.
        public static float FaintBlackout(float faintedSeconds, float faintSeconds, float start, float end) =>
            Mathf.Lerp(start, end, faintedSeconds / Mathf.Max(faintSeconds, 0.01f));

        public static float Blackout(float noAirSeconds, float graceSeconds, float mostAlive, bool isBlackedOut) {
            if (isBlackedOut)
                return 1f;

            return Mathf.Clamp01(noAirSeconds / Mathf.Max(graceSeconds, 0.01f)) * mostAlive;
        }
    }
}
