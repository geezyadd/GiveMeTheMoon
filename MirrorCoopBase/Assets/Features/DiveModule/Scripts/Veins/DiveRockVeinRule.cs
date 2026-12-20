using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Veins {
    // Where a rock's veins lie, which one a hit strikes and how much health one has.
    public static class DiveRockVeinRule {
        public const int NO_VEIN = -1;

        private const float GOLDEN_ANGLE_DEGREES = 137.50776f;

        // The way out of the rock's middle to one of its veins: spread evenly all around, so some are seen from any side.
        public static Vector3 Direction(int index, int count) {
            float y = 1f - 2f * (index + 0.5f) / Mathf.Max(count, 1);
            float flat = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y));
            float angle = index * GOLDEN_ANGLE_DEGREES * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(angle) * flat, y, Mathf.Sin(angle) * flat);
        }

        // The closed vein nearest to the point and no farther than the reach, or NO_VEIN.
        public static int ClosedVeinAt(IReadOnlyList<DiveRockVein> veins, Vector3 localPoint, float reach) {
            int nearest = NO_VEIN;
            float nearestDistance = reach;
            for (int i = 0; i < veins.Count; i++) {
                float distance = Vector3.Distance(veins[i].LocalPoint, localPoint);
                if (veins[i].IsOpen || distance > nearestDistance)
                    continue;
                nearest = i;
                nearestDistance = distance;
            }
            return nearest;
        }

        public static int CountOpen(IReadOnlyList<DiveRockVein> veins) {
            int open = 0;
            for (int i = 0; i < veins.Count; i++) {
                if (veins[i].IsOpen)
                    open++;
            }
            return open;
        }

        // A vein's health: opening all of them takes the rock's health divided by how much more a hit on a vein does.
        public static float Health(float rockHealth, int veinCount, float damageMultiplier) =>
            rockHealth / Mathf.Max(veinCount, 1) / Mathf.Max(damageMultiplier, 0.01f);
    }
}
