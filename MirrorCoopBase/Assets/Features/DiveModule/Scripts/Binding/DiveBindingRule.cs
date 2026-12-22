using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Binding {
    // Which rocks the binding bomb grips: every live, breakable rock whose centre is within the bomb's reach.
    public static class DiveBindingRule {
        public static void CollectInReach(IReadOnlyList<DiveAsteroidHealth> rocks, Vector3 center, float reach,
            List<DiveAsteroidHealth> gripped) {
            float reachSquared = reach * reach;
            for (int i = 0; i < rocks.Count; i++) {
                DiveAsteroidHealth rock = rocks[i];
                if (rock != null && rock.IsAlive && rock.IsUnbreakable == false
                    && (rock.transform.position - center).sqrMagnitude <= reachSquared)
                    gripped.Add(rock);
            }
        }
    }
}
