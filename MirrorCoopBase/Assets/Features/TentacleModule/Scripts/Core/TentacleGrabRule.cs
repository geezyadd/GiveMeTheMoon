using UnityEngine;

namespace Features.TentacleModule.Scripts.Core {
    // Picks where a tentacle grabs from the box around the hull (ship space): on one side, along the hull, at the deck
    // edge; it grows out of the void beside, below and a bit behind that point.
    public static class TentacleGrabRule {
        // side: +1 or -1; along: -1..1 of the hull's half length (already scaled by the allowed share).
        public static TentacleGrab Pick(Vector3 hullCenter, Vector3 hullHalfExtents, float deckTopY, float side, float along,
                                        float grabHeight, float rootOut, float rootDown, float rootBack) {
            float sign = side < 0f ? -1f : 1f;
            Vector3 grip = new(hullCenter.x + sign * hullHalfExtents.x,
                               deckTopY + grabHeight,
                               hullCenter.z + Mathf.Clamp(along, -1f, 1f) * hullHalfExtents.z);
            Vector3 root = grip + new Vector3(sign * rootOut, -rootDown, -rootBack);
            return new TentacleGrab(grip, root, sign);
        }
    }
}
