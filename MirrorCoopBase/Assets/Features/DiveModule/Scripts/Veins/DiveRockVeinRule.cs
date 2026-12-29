using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Veins {
    // Where a rock's veins lie, which one a hit strikes, what the hit does and how many are open.
    public static class DiveRockVeinRule {
        public const int NO_VEIN = -1;
        // Less health than this is only a rounding of the sums: the vein is open.
        private const float ROUNDING = 0.001f;

        // Where the veins are, out of the spots they can lie on: each as far from the others as can be, so some are seen from
        // any side. The first one is picked by the roll (0 to 1).
        public static void PickSpots(IReadOnlyList<Vector3> candidates, int count, float roll, List<Vector3> spots) {
            spots.Clear();
            if (candidates.Count == 0 || count <= 0)
                return;

            spots.Add(candidates[Mathf.Min((int)(roll * candidates.Count), candidates.Count - 1)]);
            while (spots.Count < Mathf.Min(count, candidates.Count))
                spots.Add(FarthestFrom(spots, candidates));
        }

        private static Vector3 FarthestFrom(List<Vector3> spots, IReadOnlyList<Vector3> candidates) {
            Vector3 farthest = candidates[0];
            float farthestDistance = -1f;
            foreach (Vector3 candidate in candidates) {
                float nearest = float.MaxValue;
                foreach (Vector3 spot in spots)
                    nearest = Mathf.Min(nearest, Vector3.Distance(spot, candidate));
                if (nearest <= farthestDistance)
                    continue;
                farthest = candidate;
                farthestDistance = nearest;
            }
            return farthest;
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

        // A hit on a closed vein: every point of the vein's health it takes does the vein's damage to the rock at once, spread
        // evenly over that health. What the hit has beyond the vein's health is left for the plain stone.
        public static DiveRockVeinStrike Strike(float healthShare, float damage, float veinHealth, float veinDamage) {
            float health = Mathf.Max(healthShare * veinHealth, 0f);
            float taken = Mathf.Clamp(damage, 0f, health);
            float share = health - taken < ROUNDING ? 0f : (health - taken) / veinHealth;
            return new DiveRockVeinStrike(share, (healthShare - share) * veinDamage, Mathf.Max(damage - taken, 0f));
        }

        public static int CountOpen(IReadOnlyList<DiveRockVein> veins) {
            int open = 0;
            for (int i = 0; i < veins.Count; i++) {
                if (veins[i].IsOpen)
                    open++;
            }
            return open;
        }
    }
}
