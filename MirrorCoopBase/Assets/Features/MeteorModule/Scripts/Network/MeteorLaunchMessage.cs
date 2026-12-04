using Features.MeteorModule.Scripts.Core;
using Mirror;

namespace Features.MeteorModule.Scripts.Network {
    // One meteor launched on the server, aimed at the ship by its pose and velocity at that moment: every peer flies
    // it along the same line on the network clock.
    public struct MeteorLaunchMessage : NetworkMessage {
        public int ShowerId;
        public ushort Index;
        public MeteorLaunch Meteor;
    }
}
