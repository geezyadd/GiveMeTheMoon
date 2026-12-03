using UnityEngine;

namespace Features.PoiEyeModule.Core {
    // One player as the eye sees them this physics step (from the path's server view): alive, knocked down, holding
    // the path's mark, inside the path's zone (start, bridge or finish), on the bridge or the finish (not the start),
    // and where the body's middle is in the path's axes (x across, y up, z along).
    public readonly struct PoiEyeWalker {
        public string Id { get; }
        public bool IsAlive { get; }
        public bool IsKnockedDown { get; }
        public bool HasMark { get; }
        public bool IsOnPath { get; }
        public bool IsOnBridge { get; }
        public Vector3 Local { get; }

        public PoiEyeWalker(string id, bool isAlive, bool isKnockedDown, bool hasMark, bool isOnPath, bool isOnBridge, Vector3 local) {
            Id = id;
            IsAlive = isAlive;
            IsKnockedDown = isKnockedDown;
            HasMark = hasMark;
            IsOnPath = isOnPath;
            IsOnBridge = isOnBridge;
            Local = local;
        }

        public Vector2 Floor =>
            new(Local.x, Local.z);
    }
}
