using UnityEngine;

namespace Features.PirateModule.Core {
    // The way to an island around its rocks instead of into them. Rays up and down tell where the pirate is against the
    // island's real shape (its bounding box is far wider than its top). Under the island (its rock above) it gets out
    // sideways, away from the island's middle. Beside it (no rock above or below) it rises until it is above the top
    // rock, then goes over at that height toward the spot above the target. Over it (its rock below, nothing above) it
    // goes straight to the target, even below the top rock's height (the landing spot is usually lower than the
    // highest rock).
    public sealed class PirateReturnRule : IPirateReturnRule {
        private const float AT_TARGET_SQR = 0.01f;

        public Vector3 Steer(Bounds island, Vector3 position, Vector3 target, bool isRockAbove, bool isRockBelow, float clearance) {
            if (isRockAbove)
                return OutFromUnder(island, position);

            if (isRockBelow)
                return Toward(position, target);

            float cruise = island.max.y + clearance;
            if (position.y < cruise)
                return Vector3.up;

            return Toward(position, new Vector3(target.x, Mathf.Max(target.y, cruise), target.z));
        }

        private static Vector3 Toward(Vector3 position, Vector3 target) {
            Vector3 direction = target - position;
            return direction.sqrMagnitude > AT_TARGET_SQR ? direction.normalized : Vector3.zero;
        }

        private static Vector3 OutFromUnder(Bounds island, Vector3 position) {
            Vector3 away = position - island.center;
            away.y = 0f;
            return away.sqrMagnitude > AT_TARGET_SQR ? away.normalized : Vector3.right;
        }
    }
}
