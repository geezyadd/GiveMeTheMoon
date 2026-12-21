using UnityEngine;

namespace Features.DiveTutorialModule.Death {
    // Which place of death is kept: the one of a death going on, else the last one until the player is back near it.
    public static class DiveDeathMarkRule {
        public static Vector3? Next(Vector3? kept, bool isDead, bool wasDead, Vector3 position, float arrivedMeters) {
            if (isDead)
                return wasDead ? kept : position;

            return kept.HasValue && Vector3.Distance(kept.Value, position) <= arrivedMeters ? null : kept;
        }
    }
}
