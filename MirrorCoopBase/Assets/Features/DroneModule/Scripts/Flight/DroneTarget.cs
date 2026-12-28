using UnityEngine;

namespace Features.DroneModule.Flight {
    // Where a drone flies: to within this many metres of the point, with nothing between them. Body is what the point is
    // inside of (a rock), which does not count as in the way; null for a place in the open.
    public readonly struct DroneTarget {
        public readonly Vector3 Point;
        public readonly float StopMeters;
        public readonly Transform Body;

        public DroneTarget(Vector3 point, float stopMeters, Transform body = null) {
            Point = point;
            StopMeters = stopMeters;
            Body = body;
        }
    }
}
