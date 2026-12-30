using UnityEngine;

namespace Features.PlaneModule {
    // A player's ride: where and when they called the plane, which every peer makes the same approach from, and whether it
    // still goes on. The number tells one ride from the next: a peer that ended a ride by itself does not begin it again.
    public struct PlaneRide {
        public byte Number;
        // The place of the plane in the configuration's list.
        public byte Model;
        public bool IsOn;
        // Ended by the pilot, who jumps out; otherwise the ride just stops (a death, a respawn).
        public bool HasJumpedOut;
        // The plane flew into something big; its pilot is dead.
        public bool HasCrashed;
        // On the server's clock.
        public double StartTime;
        public double EndTime;
        // How long the player may fly, counted from the cabin.
        public float FlightSeconds;
        // The player as they called it: where, how they drifted, whether they stood on something.
        public Vector3 Position;
        public Vector3 Velocity;
        public bool IsStanding;
        // The plane's course, where the rope catches it, from the player, and whether it climbs out there from deep below.
        public Quaternion Rotation;
        public Vector3 PassOffset;
        public bool IsClimbing;
    }
}
