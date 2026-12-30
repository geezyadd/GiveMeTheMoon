using UnityEngine;

namespace Features.PlayerReplicaModule.Packets {
    // One snapshot of a player's body that its owner sends about 30 times a second over the unreliable channel. It is
    // always complete, never a difference to the previous one, so a lost packet breaks nothing. Positions, velocity and
    // the walk direction are in the axes of the platform the owner stands on (0 = the still world).
    // Public fields, so the network layer can write and read it without hand-written serializers.
    public struct BodyStatePacket {
        // Grows by one with every packet; packets older than the last applied one are dropped.
        public ushort Number;
        public uint CarrierId;
        public Vector3 RelativePosition;
        public Vector3 RelativeVelocity;
        // The walk input, already turned by the owner's camera.
        public Vector2 WalkDirection;
        // The look direction around the platform's up axis, see YawCompression.
        public ushort LookYaw;
        // The look up and down, whole degrees from the horizon, plus down.
        public sbyte LookPitch;
        public BodyStateFlags States;
        // Grows by one with every jump, so a copy sees a jump even when the packet of that moment was lost.
        public byte JumpCount;
        // Grows by one with every attack press (IAttackPresses), so a copy attacks even when the packet of that moment
        // was lost.
        public byte AttackCount;
        // Grows by one with every emote played (IEmotePlays), so a copy emotes even when the packet of that moment was
        // lost; EmoteIndex is the catalog index of the emote played last.
        public byte EmoteCount;
        public byte EmoteIndex;
        // The number of the server's last move of this body (BodyStateChannel.ServerPlace / ServerShift), so a copy can
        // tell packets sent before a move from those sent after it.
        public byte PlaceCount;
        // When the owner took this snapshot, in server time: stamped by a client owner, checked and set by the server
        // (BodyStateChannel, OwnerStamp).
        public double ServerTime;

        public bool Has(BodyStateFlags flag) =>
            (States & flag) != 0;
    }
}
