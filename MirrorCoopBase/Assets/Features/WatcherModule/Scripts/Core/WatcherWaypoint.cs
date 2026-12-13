using UnityEngine;

namespace Features.WatcherModule.Core {
    // Where to fly next (ship space): the goal itself, or a point on the way around the hull (no slowing down there).
    public readonly struct WatcherWaypoint {
        public Vector3 Point { get; }
        public bool IsGoal { get; }

        public WatcherWaypoint(Vector3 point, bool isGoal) {
            Point = point;
            IsGoal = isGoal;
        }
    }
}
