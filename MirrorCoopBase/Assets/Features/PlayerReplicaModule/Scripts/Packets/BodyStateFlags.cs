using System;

namespace Features.PlayerReplicaModule.Packets {
    // The owner's on / off states in one byte of the state packet.
    [Flags]
    public enum BodyStateFlags : byte {
        None = 0,
        Sprinting = 1 << 0,
        Grounded = 1 << 1,
        JumpHeld = 1 << 2,
        Seated = 1 << 3,
        Dead = 1 << 4,
        // The owner's emote plays (IEmotePlays.IsEmoting); a copy stops its emote as soon as this is off.
        Emoting = 1 << 5,
        // The body drifts in open space (no gravity, pushed along by its drift): a copy follows it like a walking owner,
        // ahead along its velocity and without the height dead zone that is there for jumps.
        Drifting = 1 << 6,
        // The owner's movement brakes the body as a slide after the ship caught it (CharacterMovableBase.IsCatchSliding):
        // a copy brakes the same soft way meanwhile instead of stopping dead.
        CatchSliding = 1 << 7
    }
}
