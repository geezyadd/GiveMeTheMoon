using Features.MeteorModule.Scripts.Core;
using Mirror;
using UnityEngine;

namespace Features.MeteorModule.Scripts.Network {
    // A shower started on the server: every peer flies the same meteors along the same lines on the network clock.
    // Sent once; joining is closed in flight, so no late joiner needs it.
    public struct MeteorShowerMessage : NetworkMessage {
        public int ShowerId;
        public Vector3 Direction;
        public double WarningTime;
        public MeteorLaunch[] Meteors;
    }
}
