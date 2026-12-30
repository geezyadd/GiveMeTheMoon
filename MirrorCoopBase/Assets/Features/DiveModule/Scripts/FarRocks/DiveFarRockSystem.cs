using System.Collections.Generic;
using Features.DiveModule.Rest;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.FarRocks {
    // Server: makes objects of the far rocks a player comes near to, a few a frame, since making one is not cheap. Each
    // frame looks at a part of them. DiveRockRestSystem does the way back.
    public sealed class DiveFarRockSystem : ITickable {
        private readonly DiveFarRockModel _model;
        private readonly DiveFarRockWaker _waker;
        private readonly DiveAsteroidFieldConfiguration _configuration;
        private readonly List<Vector3> _players = new();
        private float _due;
        private int _next;

        public DiveFarRockSystem(DiveFarRockModel model, DiveFarRockWaker waker, DiveAsteroidFieldConfiguration configuration) {
            _model = model;
            _waker = waker;
            _configuration = configuration;
        }

        public void Tick() {
            int count = _model.SlotCount;
            if (NetworkServer.active == false || _waker.IsReady == false || count == 0)
                return;

            DivePlayerPlaces.Collect(_players);
            _due = Mathf.Min(_due + count * Time.deltaTime / _configuration.RestCheckSeconds, count);
            for (int woken = 0; _due >= 1f && woken < _configuration.FarRockChangesPerFrame; _due--) {
                _next = (_next + 1) % count;
                if (_model.TryGet(_next, out DiveFarRock rock) == false || IsNear(rock) == false)
                    continue;

                _waker.ServerWake(_next);
                woken++;
            }
        }

        private bool IsNear(in DiveFarRock rock) =>
            DiveRockRestRule.IsNear(rock.Position, _players, DiveRockRestRule.WakeDistance(rock.Size,
                _configuration.RestDistance, _configuration.RestDistancePerMeter), true);
    }
}
