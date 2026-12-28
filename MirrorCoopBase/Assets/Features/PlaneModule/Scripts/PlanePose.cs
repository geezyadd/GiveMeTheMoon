using UnityEngine;

namespace Features.PlaneModule {
    // The plane as its pilot sent it: public fields so that the network layer serializes it.
    public struct PlanePose {
        // When the pilot took it, on the server's clock.
        public double Time;
        public Vector3 Position;
        public Quaternion Rotation;
        public Vector3 Velocity;
    }
}
