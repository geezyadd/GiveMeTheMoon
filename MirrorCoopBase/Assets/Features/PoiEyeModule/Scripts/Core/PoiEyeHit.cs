using UnityEngine;

namespace Features.PoiEyeModule.Core {
    // A shot that arrived this physics step: whom it was for and where its blast goes off, in the path's axes.
    public readonly struct PoiEyeHit {
        public string TargetId { get; }
        public Vector3 Center { get; }

        public PoiEyeHit(string targetId, Vector3 center) {
            TargetId = targetId;
            Center = center;
        }
    }
}
