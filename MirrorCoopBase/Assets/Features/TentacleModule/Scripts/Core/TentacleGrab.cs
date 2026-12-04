using UnityEngine;

namespace Features.TentacleModule.Scripts.Core {
    // Where a tentacle holds the ship: the point on the bow it grips (ship space) and where it grows from, fixed in
    // the world (ahead of where the ship will stop), with the way it faces.
    public readonly struct TentacleGrab {
        public Vector3 GripLocal { get; }
        public Vector3 RootWorld { get; }
        public Quaternion RootRotation { get; }

        public TentacleGrab(Vector3 gripLocal, Vector3 rootWorld, Quaternion rootRotation) {
            GripLocal = gripLocal;
            RootWorld = rootWorld;
            RootRotation = rootRotation;
        }
    }
}
