using UnityEngine;

namespace Features.DiveModule.Death {
    // From how far a crystal hanging in space is seen: a longer one from farther. Over the last part of that distance it
    // shrinks to nothing, so it never pops in or out.
    public static class DiveCrystalSightRule {
        private const float SHRINK_FROM_SHARE = 0.8f;

        // How much of its size a crystal shows: 1 is all of it, 0 is out of sight.
        public static float ShownShare(float distance, float sightMeters) =>
            Mathf.InverseLerp(sightMeters, sightMeters * SHRINK_FROM_SHARE, distance);
    }
}
