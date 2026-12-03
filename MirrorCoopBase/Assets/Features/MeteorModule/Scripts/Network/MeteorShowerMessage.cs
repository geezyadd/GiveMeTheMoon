using Mirror;

namespace Features.MeteorModule.Scripts.Network {
    // A shower started on the server: how many meteors it will launch. Each comes in its own MeteorLaunchMessage.
    // Joining is closed in flight, so no late joiner needs it.
    public struct MeteorShowerMessage : NetworkMessage {
        public int ShowerId;
        public ushort Count;
    }
}
