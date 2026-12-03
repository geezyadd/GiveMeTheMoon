using Features.ShipModule.Scripts;
using UnityEngine;

namespace Features.TentacleModule.Scripts.Core {
    // Server: one tentacle holding the ship: where, its health, when it jerks next, and how far it lets the ship turn:
    // a turn that pulls the grip further from the root is refused once the tentacle is pulled taut (the root-to-grip
    // distance at TautShare of its reach), so the helm turns the held ship only as far as the tentacle gives.
    public sealed class TentacleAnchor : IShipTurnLimit {
        public const float TAUT_SHARE = 0.7f;

        public int Id { get; }
        public ShipBase Ship { get; }
        public TentacleGrab Grab { get; }
        public float Health { get; private set; }
        public double NextJerkTime { get; set; }
        // Until then it is still reaching for the hull: the ship flies on.
        public double HoldTime { get; }
        // It took hold of the ship (from HoldTime on, if the grip was within reach then).
        public bool IsHolding { get; set; }
        public float ReachMeters { get; }
        public float TautMeters => ReachMeters * TAUT_SHARE;

        private readonly Vector3 _gripFromPosition;

        // gripFromPosition: the grip from the ship's flight position in the ship's turn (its scale applied).
        public TentacleAnchor(int id, ShipBase ship, TentacleGrab grab, float health, double holdTime, double nextJerkTime,
                              float reachMeters, Vector3 gripFromPosition) {
            Id = id;
            Ship = ship;
            Grab = grab;
            Health = health;
            HoldTime = holdTime;
            NextJerkTime = nextJerkTime;
            ReachMeters = reachMeters;
            _gripFromPosition = gripFromPosition;
        }

        // Takes the damage; true when this hit used the last of its health.
        public bool TakeDamage(float damage) {
            if (Health <= 0f)
                return false;

            Health -= damage;
            return Health <= 0f;
        }

        public bool AllowsTurn(Vector3 position, Quaternion from, Quaternion to) =>
            TentacleReachRule.AllowsTurn(Grab.RootWorld, position, _gripFromPosition, from, to, TautMeters);
    }
}
