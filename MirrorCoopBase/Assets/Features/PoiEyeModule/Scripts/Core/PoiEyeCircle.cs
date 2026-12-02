using System;
using UnityEngine;

namespace Features.PoiEyeModule.Core {
    // A circle the eye put under a player on red: whose it is and its middle on the bridge's floor, in the path's axes
    // (x across, z along). Public fields: Mirror sends it as it is.
    [Serializable]
    public struct PoiEyeCircle {
        public string PlayerId;
        public Vector2 Center;

        public PoiEyeCircle(string playerId, Vector2 center) {
            PlayerId = playerId;
            Center = center;
        }
    }
}
