using System.Collections.Generic;
using Features.DiveModule.FarRocks;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Rest {
    // Server: a rock far from every player becomes a far rock, data with no object (DiveFarRocks), a few a frame. One that
    // was hit keeps its object. A rock nearer than that but past the sleep distance keeps its object too and rests until a
    // player comes near or something moves it. The field has many rocks, so each frame looks at a part of them and all are seen within the check time.
    public sealed class DiveRockRestSystem : ITickable {
        private readonly DiveRockRegistry _rocks;
        private readonly DiveFarRockWaker _farRocks;
        private readonly DiveAsteroidFieldConfiguration _configuration;
        private readonly List<Vector3> _players = new();
        private float _due;
        private int _next;

        public DiveRockRestSystem(DiveRockRegistry rocks, DiveFarRockWaker farRocks,
            DiveAsteroidFieldConfiguration configuration) {
            _farRocks = farRocks;
            _rocks = rocks;
            _configuration = configuration;
        }

        public void Tick() {
            int count = _rocks.Rocks.Count;
            if (NetworkServer.active == false || count == 0)
                return;

            DivePlayerPlaces.Collect(_players);
            _due = Mathf.Min(_due + count * Time.deltaTime / _configuration.RestCheckSeconds, count);
            for (int stored = 0; _due >= 1f && stored < _configuration.FarRockChangesPerFrame && _rocks.Rocks.Count > 0; _due--) {
                _next = (_next + 1) % _rocks.Rocks.Count;
                if (TryStore(_rocks.Rocks[_next]))
                    stored++;
            }
        }

        // False: the rock stays an object.
        private bool TryStore(DiveAsteroidHealth rock) {
            DiveRockRest rest = rock.Rest;
            Transform place = rock.transform;
            float size = place.localScale.x;
            // Always with the margin, resting or not: at the bare distance the far rocks wake again.
            bool isObject = DiveRockRestRule.IsNear(place.position, _players, DiveRockRestRule.WakeDistance(size,
                _configuration.RestDistance, _configuration.RestDistancePerMeter), isResting: false);
            if (_farRocks.IsReady && rest.ServerCanLeave(isObject, _configuration.RestSpeed) && rock.IsUntouched) {
                _farRocks.ServerStore(rock);
                return true;
            }

            bool isNear = DiveRockRestRule.IsNear(place.position, _players, DiveRockRestRule.WakeDistance(size,
                _configuration.SleepDistance, _configuration.SleepDistancePerMeter), rest.IsResting);
            rest.ServerCheck(isNear, _configuration.RestSpeed);
            return false;
        }
    }
}
