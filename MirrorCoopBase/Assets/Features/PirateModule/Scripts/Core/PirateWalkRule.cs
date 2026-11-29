using System.Collections.Generic;
using UnityEngine;

namespace Features.PirateModule.Core {
    // Where a pirate walks next on its island and when it is there: every walk goes to another point, picked at random.
    public sealed class PirateWalkRule : IPirateWalkRule {
        public int PickNext(int currentIndex, int pointCount, System.Random random) {
            if (pointCount <= 0)
                return -1;
            if (pointCount == 1)
                return 0;
            if (currentIndex < 0 || currentIndex >= pointCount)
                return random.Next(pointCount);

            // One of the other points: skip the current one.
            int pick = random.Next(pointCount - 1);
            return pick >= currentIndex ? pick + 1 : pick;
        }

        public int FindNearest(IReadOnlyList<Vector3> points, Vector3 position) {
            int nearest = -1;
            float nearestSqr = float.PositiveInfinity;
            for (int i = 0; i < points.Count; i++) {
                float sqr = (points[i] - position).sqrMagnitude;
                if (sqr < nearestSqr) {
                    nearestSqr = sqr;
                    nearest = i;
                }
            }

            return nearest;
        }

        public bool HasArrived(Vector3 position, Vector3 target, float arriveDistance) {
            Vector3 flat = target - position;
            flat.y = 0f;
            return flat.sqrMagnitude <= arriveDistance * arriveDistance;
        }

        public float PickRestSeconds(float minSeconds, float maxSeconds, System.Random random) =>
            minSeconds + (float)random.NextDouble() * Mathf.Max(0f, maxSeconds - minSeconds);
    }
}
