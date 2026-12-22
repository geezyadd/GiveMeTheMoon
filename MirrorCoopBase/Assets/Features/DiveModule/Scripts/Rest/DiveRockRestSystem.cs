using System.Collections.Generic;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Rest {
    // Server: lets the rocks far from every player rest and wakes them when a player comes near or something moved them.
    // The field has a thousand rocks, so each frame looks at a part of them and all are seen within the check time.
    public sealed class DiveRockRestSystem : ITickable {
        private readonly DiveRockRegistry _rocks;
        private readonly DiveAsteroidFieldConfiguration _configuration;
        private readonly List<Vector3> _players = new();
        private float _due;
        private int _next;

        public DiveRockRestSystem(DiveRockRegistry rocks, DiveAsteroidFieldConfiguration configuration) {
            _rocks = rocks;
            _configuration = configuration;
        }

        public void Tick() {
            int count = _rocks.Rocks.Count;
            if (NetworkServer.active == false || count == 0)
                return;

            CollectPlayers();
            _due = Mathf.Min(_due + count * Time.deltaTime / _configuration.RestCheckSeconds, count);
            for (; _due >= 1f; _due--) {
                _next = (_next + 1) % count;
                Check(_rocks.Rocks[_next]);
            }
        }

        private void Check(DiveAsteroidHealth rock) {
            DiveRockRest rest = rock.Rest;
            Transform place = rock.transform;
            float wakeDistance = DiveRockRestRule.WakeDistance(place.localScale.x, _configuration.RestDistance,
                _configuration.RestDistancePerMeter);
            rest.ServerCheck(DiveRockRestRule.IsNear(place.position, _players, wakeDistance, rest.IsResting),
                _configuration.RestSpeed);
        }

        private void CollectPlayers() {
            _players.Clear();
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values)
                if (connection.identity != null && connection.identity.TryGetComponent(out PlayerCrystals player))
                    _players.Add(player.Position);
        }
    }
}
