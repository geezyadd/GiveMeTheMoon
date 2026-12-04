using Mirror;

namespace Features.TentacleModule.Scripts.Network {
    // A tentacle jerked the ship: every peer plays the jerk on its view.
    public struct TentacleJerkMessage : NetworkMessage {
        public int Id;
    }
}
