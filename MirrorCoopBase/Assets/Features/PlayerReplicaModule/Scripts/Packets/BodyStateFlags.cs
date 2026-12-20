using System;

namespace Features.PlayerReplicaModule.Packets {
    // The owner's on / off states in two bytes of the state packet.
    [Flags]
    public enum BodyStateFlags : ushort {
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
        CatchSliding = 1 << 7,
        // Something pulls the body along faster than its legs (the stretched rope): a copy follows it like a drifting
        // one, though it may still be over the floor, and its own legs do not brake it.
        Pulled = 1 << 8,
        // The rope carries the body off a floor (CharacterMovableBase.IsLaunched): a copy is weightless too and shows
        // the hop.
        Launched = 1 << 9
    }
}
