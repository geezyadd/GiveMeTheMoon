using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.FarRocks {
    // Which of a rock's models shows it from afar, as Unity's LODGroup picks it for the rock's object.
    public static class DiveFarRockLodRule {
        public const int NOT_SEEN = -1;

        // The rock's height on the screen, a share of the screen's, is this divided by its distance and times its size.
        public static float ScreenShare(float verticalFieldOfView, float lodBias) =>
            lodBias / (2f * Mathf.Tan(verticalFieldOfView * 0.5f * Mathf.Deg2Rad));

        // Each model shows while the rock is at least this high on the screen, the best model first.
        public static int LodAt(float height, IReadOnlyList<float> leastHeights) {
            for (int i = 0; i < leastHeights.Count; i++)
                if (height >= leastHeights[i])
                    return i;

            return NOT_SEEN;
        }
    }
}
