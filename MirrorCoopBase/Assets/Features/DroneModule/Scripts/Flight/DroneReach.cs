using UnityEngine;

namespace Features.DroneModule.Flight {
    // When a drone is at its target, and when it can fly to it straight.
    public static class DroneReach {
        private const float SIGHT_RADIUS = 0.1f;

        public static bool IsThere(DroneObstacles obstacles, Vector3 position, in DroneTarget target) =>
            (target.Point - position).sqrMagnitude <= target.StopMeters * target.StopMeters
            && obstacles.IsClear(position, target.Point, SIGHT_RADIUS, target.Body);

        // end: where it would stop, a little within the reach.
        public static bool TryStraight(DroneObstacles obstacles, Vector3 from, in DroneTarget target, float radius, out Vector3 end) {
            Vector3 back = from - target.Point;
            end = target.Point + Vector3.ClampMagnitude(back, target.StopMeters * 0.9f);
            return obstacles.IsClear(from, end, radius, target.Body)
                   && obstacles.IsClear(end, target.Point, SIGHT_RADIUS, target.Body);
        }
    }
}
