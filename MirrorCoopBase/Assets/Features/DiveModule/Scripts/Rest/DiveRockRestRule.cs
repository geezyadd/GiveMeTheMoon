using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Rest {
    // Whether a rock is far enough from every player to rest: a bigger one is seen turning from farther off.
    public static class DiveRockRestRule {
        // A rock rests only this much past the distance it wakes at, so one at the edge does not go to and fro.
        private const float REST_MARGIN = 1.1f;

        public static float WakeDistance(float size, float leastDistance, float distancePerMeter) =>
            Mathf.Max(leastDistance, size * distancePerMeter);

        public static bool IsNear(Vector3 rock, IReadOnlyList<Vector3> players, float wakeDistance, bool isResting) {
            float distance = isResting ? wakeDistance : wakeDistance * REST_MARGIN;
            for (int i = 0; i < players.Count; i++)
                if ((players[i] - rock).sqrMagnitude <= distance * distance)
                    return true;

            return false;
        }
    }
}
