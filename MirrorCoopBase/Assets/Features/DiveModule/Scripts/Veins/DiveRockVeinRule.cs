using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Veins {
    // Where a rock's veins lie, which one a hit strikes and how much health one has.
    public static class DiveRockVeinRule {
        public const int NO_VEIN = -1;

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
