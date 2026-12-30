using System.Collections.Generic;
using Features.DiveModule;
using Features.OxygenModule.Scripts;
using Features.PlayerLifeModule.Scripts;
using UnityEngine;

namespace Features.CompassModule {
    // What the local player's compass points at now: the shop while they are out of its air, the living crewmates, and the
    // far island while it is marked for them. Only where there is a shop: the dive, not the lobby.
    public sealed class CompassTargetFinder {
        private readonly AirZones _airZones;
        private readonly IPlayerBodyRegistry _bodies;
        private readonly DiveIslandMarkModel _islandMark;

        public CompassTargetFinder(AirZones airZones, IPlayerBodyRegistry bodies, DiveIslandMarkModel islandMark) {
            _airZones = airZones;
            _bodies = bodies;
            _islandMark = islandMark;
        }

        // False: no compass now.
        public bool TryFind(List<CompassTarget> targets, out Vector3 player) {
            targets.Clear();
            player = default;
            PlayerLifeBody local = _bodies.LocalBody;
            if (local == null || local.LifeState == PlayerLifeState.Dead || _airZones.TryFindShop(out Vector3 shop) == false)
                return false;

            player = local.transform.position;
            if (_airZones.IsNearShop(player) == false)
                targets.Add(new CompassTarget(CompassMarkKind.Shop, shop));

            if (_islandMark.Place.HasValue)
                targets.Add(new CompassTarget(CompassMarkKind.Island, _islandMark.Place.Value));

            IReadOnlyList<PlayerLifeBody> bodies = _bodies.ClientBodies;
            for (int i = 0; i < bodies.Count; i++)
                if (bodies[i] != null && bodies[i] != local && bodies[i].LifeState != PlayerLifeState.Dead)
                    targets.Add(new CompassTarget(CompassMarkKind.Crewmate, bodies[i].transform.position));

            return true;
        }
    }
}
