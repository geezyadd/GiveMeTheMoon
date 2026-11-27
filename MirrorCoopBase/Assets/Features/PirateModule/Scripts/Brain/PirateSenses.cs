using System.Collections.Generic;
using Features.PirateModule.Core;
using Features.PlayerLifeModule.Scripts;
using UnityEngine;

namespace Features.PirateModule.Brain {
    // What the pirates see, on the server: the living players' bodies (PlayerLifeModule's server list). Shared by every
    // pirate's tree; it only reads the list, so the player systems do not know about pirates.
    public sealed class PirateSenses {
        private readonly IPlayerBodyRegistry _playerBodyRegistry;
        private readonly IPirateSightRule _sightRule;
        private readonly List<Vector3> _players = new();

        public PirateSenses(IPlayerBodyRegistry playerBodyRegistry, IPirateSightRule sightRule) {
            _playerBodyRegistry = playerBodyRegistry;
            _sightRule = sightRule;
        }

        // The nearest living player within the distance of the watcher.
        public bool TryFindNearestPlayer(Vector3 watcher, float maxDistance, out Vector3 player) {
            _players.Clear();
            IReadOnlyList<PlayerLifeBody> bodies = _playerBodyRegistry.ServerBodies;
            for (int i = 0; i < bodies.Count; i++) {
                PlayerLifeBody body = bodies[i];
                if (body != null && body.LifeState == PlayerLifeState.Alive)
                    _players.Add(body.transform.position);
            }

            if (_sightRule.TryFindNearest(_players, watcher, maxDistance, out int index)) {
                player = _players[index];
                return true;
            }

            player = default;
            return false;
        }
    }
}
