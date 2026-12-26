using UnityEngine;

namespace Features.PlaneModule {
    // Whether the player flies a plane, and where it appeared. The number tells one ride from the next: a peer that ended
    // a ride by itself does not begin it again.
    public struct PlaneRide {
        public byte Number;
        public bool IsOn;
        public Vector3 Position;
        public Quaternion Rotation;
    }
}
