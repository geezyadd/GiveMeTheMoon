using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Ricochet {
    // Which rock the laser hops on to next: the nearest live, breakable one within reach it has not hopped on yet.
    public static class DiveRicochetRule {
        public static DiveAsteroidHealth Nearest(IReadOnlyList<DiveAsteroidHealth> rocks,
            ICollection<DiveAsteroidHealth> visited, Vector3 from, float reach) {
            DiveAsteroidHealth nearest = null;
            float best = reach * reach;
            for (int i = 0; i < rocks.Count; i++) {
                DiveAsteroidHealth rock = rocks[i];
                if (rock == null || rock.IsAlive == false || rock.IsUnbreakable || visited.Contains(rock))
                    continue;

                float distance = (rock.transform.position - from).sqrMagnitude;
                if (distance >= best)
                    continue;

                best = distance;
                nearest = rock;
            }

            return nearest;
        }
    }
}
