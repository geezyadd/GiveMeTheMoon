using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // Where a flight of the yellow plane ends: beside this place, so high over it and so far past the nearest point.
    public readonly struct YellowPlaneEnd {
        public readonly Vector3 Goal;
        public readonly float Height;
        public readonly float MetersPast;

        public YellowPlaneEnd(Vector3 goal, float height, float metersPast) {
            Goal = goal;
            Height = height;
            MetersPast = metersPast;
        }
    }
}
