using UnityEngine;

namespace Features.DiveTutorialModule.Death {
    // Which place of death is kept: the one of a death going on, else the last one until the player is back near it or it
    // is not worth going to any more (nothing lies there, or the player gave it up: DiveDeathMarkPatience).
    public static class DiveDeathMarkRule {
        public static Vector3? Next(Vector3? kept, bool isDead, bool wasDead, Vector3 position, float arrivedMeters,
                                    bool isWorthGoing) {
            if (isDead)
                return wasDead ? kept : position;

            bool isDone = isWorthGoing == false
                          || (kept.HasValue && Vector3.Distance(kept.Value, position) <= arrivedMeters);
            return isDone ? null : kept;
        }
    }
}
