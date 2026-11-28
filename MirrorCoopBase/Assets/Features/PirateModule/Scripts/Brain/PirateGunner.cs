using Features.PirateModule.Configuration;
using Features.PirateModule.Core;
using UnityEngine;

namespace Features.PirateModule.Brain {
    // The pirate's weapon in the brain, on the server: aims at the chest of the player it watches and, when the shoot
    // rule allows (in range, not behind rock, the pause over) and the weapon's cooldown is over, presses the trigger
    // once with the aim off by the spread. With no pause configured it fires on the weapon's cooldown.
    // The aim is taken from the pirate's own chest, not the muzzle: the arm reaches along the aim and moves the muzzle,
    // so aiming from it fed back and swung the weapon from side to side close to the target. A player it has just
    // started to watch gets the shortest pause first, so a pirate does not fire the moment it turns.
    public sealed class PirateGunner {
        // Where a shot aims: a player's chest above their body's position, meters; the pirate aims from its own.
        private const float CHEST_HEIGHT = 1.1f;
        // Aiming that stopped this long ago starts over with a fresh pause, seconds.
        private const double NEW_SIGHT_SECONDS = 0.5;

        private readonly PirateBrainBody _body;
        private readonly IPirateShootRule _shootRule;
        private readonly PirateSenses _senses;
        private readonly PirateConfiguration _configuration;
        private readonly System.Random _random;

        private double _nextShotAt;
        private double _lastAimAt = double.NegativeInfinity;

        public PirateGunner(PirateBrainBody body, IPirateShootRule shootRule, PirateSenses senses,
            PirateConfiguration configuration, System.Random random) {
            _body = body;
            _shootRule = shootRule;
            _senses = senses;
            _configuration = configuration;
            _random = random;
        }

        // Aims at the player and fires when it may. True while the player is in range and in clear sight: the pirate
        // keeps standing and shooting instead of walking on.
        public bool AimAndShoot(Vector3 player, double now) {
            if (_body.Hand == null || _body.Hand.HasWeapon == false)
                return false;

            if (now - _lastAimAt > NEW_SIGHT_SECONDS)
                _nextShotAt = now + _configuration.ShotPauseMinSeconds;
            _lastAimAt = now;

            Vector3 from = _body.Position + Vector3.up * CHEST_HEIGHT;
            Vector3 chest = player + Vector3.up * CHEST_HEIGHT;
            Vector3 line = chest - from;
            float distance = line.magnitude;
            bool isEngaged = distance <= _configuration.ShootRange && _senses.CanSee(from, chest);
            if (_shootRule.ShouldFire(distance, _configuration.ShootRange, isEngaged, now, _nextShotAt) == false
                || _body.Hand.IsWeaponReady == false) {
                _body.Hand.ServerAimAlong(line);
                return isEngaged;
            }

            _body.Hand.ServerAimAlong(_shootRule.Spread(line, _configuration.AimSpreadDegrees, _random));
            _body.Hand.ServerPressTrigger();
            _nextShotAt = _shootRule.PickNextShotAt(now, _configuration.ShotPauseMinSeconds,
                _configuration.ShotPauseMaxSeconds, _random);
            return true;
        }
    }
}
