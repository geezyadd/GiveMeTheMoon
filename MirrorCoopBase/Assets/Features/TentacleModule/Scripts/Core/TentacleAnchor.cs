using Features.ShipModule.Scripts;

namespace Features.TentacleModule.Scripts.Core {
    // Server: one tentacle holding the ship: where, its health and when it jerks next.
    public sealed class TentacleAnchor {
        public int Id { get; }
        public ShipBase Ship { get; }
        public TentacleGrab Grab { get; }
        public float Health { get; private set; }
        public double NextJerkTime { get; set; }
        // Until then it is still reaching for the hull: the ship flies on.
        public double HoldTime { get; }

        public TentacleAnchor(int id, ShipBase ship, TentacleGrab grab, float health, double holdTime, double nextJerkTime) {
            Id = id;
            Ship = ship;
            Grab = grab;
            Health = health;
            HoldTime = holdTime;
            NextJerkTime = nextJerkTime;
        }

        // Takes the damage; true when this hit used the last of its health.
        public bool TakeDamage(float damage) {
            if (Health <= 0f)
                return false;

            Health -= damage;
            return Health <= 0f;
        }
    }
}
