using UnityEngine;

namespace Features.TentacleModule.Scripts.Core {
    // Where a tentacle holds the ship, in ship space: the point on the deck edge it grips and the point in the void
    // it grows from. Side: +1 starboard, -1 port.
    public readonly struct TentacleGrab {
        public Vector3 GripLocal { get; }
        public Vector3 RootLocal { get; }
        public float Side { get; }

        public TentacleGrab(Vector3 gripLocal, Vector3 rootLocal, float side) {
            GripLocal = gripLocal;
            RootLocal = rootLocal;
            Side = side;
        }
    }
}
