using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Binding {
    // Which rocks the binding bomb grips: every live, breakable rock whose centre is within the bomb's reach.
    public static class DiveBindingRule {
        public static void CollectInReach(IReadOnlyList<DiveAsteroidHealth> rocks, Vector3 center, float reach,
            List<DiveAsteroidHealth> gripped) {
            for (int i = 0; i < rocks.Count; i++)
                if (IsInReach(rocks[i], center, reach))
                    gripped.Add(rocks[i]);
        }

        public static bool IsInReach(DiveAsteroidHealth rock, Vector3 center, float reach) =>
            rock != null && rock.IsAlive && rock.IsUnbreakable == false
            && (rock.transform.position - center).sqrMagnitude <= reach * reach;
    }
}
