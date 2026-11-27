using System.Collections.Generic;
using UnityEngine;

namespace Features.PirateModule.Core {
    // Which player a pirate notices: the nearest one within its watch distance.
    public sealed class PirateSightRule : IPirateSightRule {
        public bool TryFindNearest(IReadOnlyList<Vector3> targets, Vector3 watcher, float maxDistance, out int index) {
            index = -1;
            float nearestSqr = maxDistance * maxDistance;
            for (int i = 0; i < targets.Count; i++) {
                float sqr = (targets[i] - watcher).sqrMagnitude;
                if (sqr <= nearestSqr) {
                    nearestSqr = sqr;
                    index = i;
                }
            }

            return index >= 0;
        }
    }
}
