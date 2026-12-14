using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule {
    // Which crack a hit opens or deepens, and how far a crack has grown.
    public static class DiveAsteroidCrackRule {
        // The crack nearer than the merge distance to the hit (the nearest one), or -1 when the hit opens a new one.
        public static int CrackAt(IReadOnlyList<DiveAsteroidCrack> cracks, Vector3 localPoint, float mergeDistance) {
            int nearest = -1;
            float nearestDistance = mergeDistance;
            for (int i = 0; i < cracks.Count; i++) {
                float distance = Vector3.Distance(cracks[i].LocalPoint, localPoint);
                if (distance > nearestDistance)
                    continue;
                nearest = i;
                nearestDistance = distance;
            }
            return nearest;
        }

        // A crack's grown share, 0 to 1: the least share shows a crack from its first hit, the full one once the
        // given share of the rock's health went into it.
        public static float Growth(float crackDamage, float maxHealth, float fullDamageShare, float leastGrowth) {
            if (crackDamage <= 0f)
                return 0f;
            float full = Mathf.Max(maxHealth * fullDamageShare, 0.0001f);
            return Mathf.Lerp(leastGrowth, 1f, Mathf.Clamp01(crackDamage / full));
        }
    }
}
