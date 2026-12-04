using Features.ShipModule.Scripts;

namespace Features.TentacleModule.Scripts.Core {
    // Server: one grabber that took a player off the flying ship: whom, and its health. Every peer shows it and its
    // catch; the server only counts the damage and says when it lets go.
    public sealed class TentacleGrabber {
        public int Id { get; }
        public ShipBase Ship { get; }
        public uint VictimNetId { get; }
        public float Health { get; private set; }

        public TentacleGrabber(int id, ShipBase ship, uint victimNetId, float health) {
            Id = id;
            Ship = ship;
            VictimNetId = victimNetId;
            Health = health;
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
