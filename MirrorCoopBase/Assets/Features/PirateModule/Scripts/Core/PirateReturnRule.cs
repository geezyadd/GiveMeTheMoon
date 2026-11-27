using UnityEngine;

namespace Features.PirateModule.Core {
    // The way back to the island for a pirate blown off it, around the rock instead of into it: a pirate lower than
    // the island's top first gets out from under it (sideways, away from its middle), then rises beside it until it is
    // above the top, then goes straight to the spot above its walk point. The island is its rocks' bounds.
    public sealed class PirateReturnRule : IPirateReturnRule {
        private const float AT_TARGET_SQR = 0.01f;

        public Vector3 Steer(Bounds island, Vector3 position, Vector3 target, float clearance, float edgeMargin) {
            float top = island.max.y + clearance;
            if (position.y >= top)
                return Toward(position, target);

            if (IsOverFootprint(island, position, edgeMargin))
                return OutFromUnder(island, position);

            return Vector3.up;
        }

        private static Vector3 Toward(Vector3 position, Vector3 target) {
            Vector3 direction = target - position;
            return direction.sqrMagnitude > AT_TARGET_SQR ? direction.normalized : Vector3.zero;
        }

        // Within the island's flat footprint, widened by the margin so a pirate rising at its edge does not scrape it.
        private static bool IsOverFootprint(Bounds island, Vector3 position, float edgeMargin) =>
            position.x > island.min.x - edgeMargin && position.x < island.max.x + edgeMargin
            && position.z > island.min.z - edgeMargin && position.z < island.max.z + edgeMargin;

        private static Vector3 OutFromUnder(Bounds island, Vector3 position) {
            Vector3 away = position - island.center;
            away.y = 0f;
            return away.sqrMagnitude > AT_TARGET_SQR ? away.normalized : Vector3.right;
        }
    }
}
