using UnityEngine;

namespace Features.MeteorModule.Scripts.Server {
    // Server: the ship's velocity over the last physics step of a flight, for the showers' aim (zero outside flight).
    public sealed class MeteorShipVelocity {
        public Vector3 Velocity { get; private set; }

        public void Set(Vector3 velocity) =>
            Velocity = velocity;
    }
}
