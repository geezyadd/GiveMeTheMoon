using UnityEngine;

namespace Features.PoiPathModule.Core {
    // What the server sees of a player's body in one physics step: alive, drifting weightless, standing on the path's
    // own floor on their feet (not knocked down, not seated, not drifting), and where the body is in the path's axes.
    public readonly struct PoiPathObservation {
        public bool IsAlive { get; }
        public bool IsDrifting { get; }
        public bool IsOnFeet { get; }
        public Vector3 Local { get; }

        public PoiPathObservation(bool isAlive, bool isDrifting, bool isOnFeet, Vector3 local) {
            IsAlive = isAlive;
            IsDrifting = isDrifting;
            IsOnFeet = isOnFeet;
            Local = local;
        }
    }
}
