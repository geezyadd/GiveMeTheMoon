using UnityEngine;

namespace Features.PirateModule.Brain {
    // How a pirate of an attacking island (PirateIsland.AttackDistance) goes for a player, shared by its tree's nodes:
    // whom it goes for, which island it meets them on, and the shooting on the way.
    public sealed class PirateHunt {
        private readonly PirateBrainBody _body;
        private readonly PirateSenses _senses;
        private readonly PirateGunner _gunner;

        public PirateHunt(PirateBrainBody body, PirateSenses senses, PirateGunner gunner) {
            _body = body;
            _senses = senses;
            _gunner = gunner;
        }

        // The nearest living player within the attack distance; none on an island that does not attack.
        public bool TryFindPrey(out Vector3 prey) {
            prey = default;
            return _body.AttackDistance > 0f && _senses.TryFindNearestPlayer(_body.Position, _body.AttackDistance, out prey);
        }

        // The patrol island nearest to the player, where the pirate goes to fight them.
        public int IslandOf(Vector3 prey) =>
            _body.FindNearestIsland(prey);

        // Aims and shoots at the player it goes for; true while one is in range and in clear sight, and the pirate faces
        // them then.
        public bool Shoot(double now) =>
            TryFindPrey(out Vector3 prey) && Shoot(prey, now);

        public bool Shoot(Vector3 prey, double now) {
            if (_gunner.AimAndShoot(prey, now) == false)
                return false;

            _body.Driver.LookAlong(prey - _body.Position);
            return true;
        }
    }
}
