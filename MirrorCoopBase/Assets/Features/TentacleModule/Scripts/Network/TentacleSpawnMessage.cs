using Mirror;
using UnityEngine;

namespace Features.TentacleModule.Scripts.Network {
    // A tentacle grabs the run's ship: where it grips (ship space) and where it grows from (world, fixed; moved by a
    // floating-origin shift on each peer). Joining is closed in flight, so no late joiner needs it.
    public struct TentacleSpawnMessage : NetworkMessage {
        public int Id;
        public Vector3 GripLocal;
        public Vector3 RootWorld;
        public Quaternion RootRotation;
    }
}
