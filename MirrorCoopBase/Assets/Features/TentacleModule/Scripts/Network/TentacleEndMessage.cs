using Mirror;

namespace Features.TentacleModule.Scripts.Network {
    // A tentacle let go: killed by the crew, or the ship stopped flying.
    public struct TentacleEndMessage : NetworkMessage {
        public int Id;
        public bool IsKilled;
    }
}
