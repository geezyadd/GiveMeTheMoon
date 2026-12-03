using Mirror;
using UnityEngine;

namespace Features.TentacleModule.Scripts.Network {
    // A tentacle grabbed the run's ship: where it grips and where it grows from, in ship space. Joining is closed in
    // flight, so no late joiner needs it.
    public struct TentacleSpawnMessage : NetworkMessage {
        public int Id;
        public Vector3 GripLocal;
        public Vector3 RootLocal;
        public float Side;
    }
}
