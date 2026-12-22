using Features.PirateModule.Body;
using Features.ShipModule.Scripts.Overboard;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PirateModule.Systems {
    // Server, a few times a second: a pirate knocked off its island drifts in open space like a player or a loose
    // item (root AGENTS.md: everything physical drifts outside platforms). Outside every overboard area it begins to
    // drift; right over a floor again after a moment it ends. The rule is the loose items' one (ShipOverboardRule);
    // what happens to a pirate that drifted too far is a later step, so its "remove" answer is ignored here.
    public sealed class PirateDriftSystem : ITickable {
        private const float CHECK_INTERVAL_SECONDS = 0.2f;

        private readonly IShipOverboardRule _shipOverboardRule;
        private readonly OverboardAreas _overboardAreas;
        private readonly PirateDriftRegistry _pirates;
        private float _nextCheckTime;

        public PirateDriftSystem(IShipOverboardRule shipOverboardRule, OverboardAreas overboardAreas,
            PirateDriftRegistry pirates) {
            _shipOverboardRule = shipOverboardRule;
            _overboardAreas = overboardAreas;
            _pirates = pirates;
        }

        public void Tick() {
            if (NetworkServer.active == false || Time.time < _nextCheckTime)
                return;

            _nextCheckTime = Time.time + CHECK_INTERVAL_SECONDS;
            for (int i = 0; i < _pirates.Pirates.Count; i++)
                Check(_pirates.Pirates[i]);
        }

        private void Check(PirateDrift pirateDrift) {
            Vector3 position = pirateDrift.Position;
            bool isDrifting = pirateDrift.IsDrifting;
            float distance = _overboardAreas.TryFindNearest(position, false, out _, out float areaDistance) ? areaDistance : 0f;
            ShipOverboardItemState state = new ShipOverboardItemState(isDrifting, _overboardAreas.Contains(position),
                _overboardAreas.IsOverFloor(position), isDrifting ? pirateDrift.DriftSeconds : 0f, distance);
            switch (_shipOverboardRule.DecideItem(state)) {
                case ShipOverboardItemDecision.BeginDrift:
                    pirateDrift.ServerBegin();
                    break;
                case ShipOverboardItemDecision.EndDrift:
                    if (pirateDrift.MayLandAt(position))
                        pirateDrift.ServerEnd();
                    break;
            }
        }
    }
}
