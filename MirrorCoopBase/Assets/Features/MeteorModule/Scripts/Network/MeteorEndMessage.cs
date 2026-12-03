using Mirror;
using UnityEngine;

namespace Features.MeteorModule.Scripts.Network {
    // The server ended one meteor early: it hit the ship or was shot down. Every peer hides it and breaks it at the
    // point.
    public struct MeteorEndMessage : NetworkMessage {
        public int ShowerId;
        public ushort Index;
        public Vector3 Point;
    }
}
