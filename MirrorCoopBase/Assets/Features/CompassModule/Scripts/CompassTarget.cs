using UnityEngine;

namespace Features.CompassModule {
    // A place in the world the compass points at.
    public readonly struct CompassTarget {
        public readonly CompassMarkKind Kind;
        public readonly Vector3 Position;

        public CompassTarget(CompassMarkKind kind, Vector3 position) {
            Kind = kind;
            Position = position;
        }
    }
}
