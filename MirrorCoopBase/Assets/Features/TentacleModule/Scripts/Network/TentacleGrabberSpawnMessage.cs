using Mirror;
using UnityEngine;

namespace Features.TentacleModule.Scripts.Network {
    // A grabber comes out beside the run's ship for a player on it: whom (their network id) and where its root sits
    // (world, fixed: the ship flies on without it; moved by a floating-origin shift on each peer). Its end is a
    // TentacleEndMessage with the same id.
    public struct TentacleGrabberSpawnMessage : NetworkMessage {
        public int Id;
        public uint VictimNetId;
        public Vector3 RootWorld;
    }
}
