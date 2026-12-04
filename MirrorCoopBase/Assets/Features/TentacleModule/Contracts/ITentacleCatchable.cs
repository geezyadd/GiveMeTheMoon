using System.Collections.Generic;
using UnityEngine;

namespace Features.TentacleModule.Contracts {
    // A body a grabber tentacle can catch (a player's ragdoll), on every peer. Every peer's tentacle reaches for it and
    // holds it; only the peer that simulates the real body moves it (the others see it through the body's own sync).
    public interface ITentacleCatchable {
        // The rigidbodies a tentacle touches it by; the tentacle stops colliding with them while it holds the body.
        public IReadOnlyList<Rigidbody> Parts { get; }
        // Where the tip takes it (its middle).
        public Vector3 GripPoint { get; }
        // How fast that middle moves (zero for a body this peer does not simulate).
        public Vector3 GripVelocity { get; }
        // Free to be caught: awake, not seated, not held by another tentacle.
        public bool CanBeCaught { get; }

        // Caught: it goes limp and stays limp while it is held.
        public void Catch();
        // Every physics step while held: its middle is pulled onto the point and carried along at that velocity.
        public void HoldAt(Vector3 point, Vector3 velocity);
        // Let go with this velocity change on every part; it gets up by itself after a moment.
        public void Throw(Vector3 velocity);
        // Let go as it is (the tentacle was knocked off).
        public void Free();
    }
}
