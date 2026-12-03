using System.Collections.Generic;
using Features.PlayerLifeModule.Scripts;
using UnityEngine;

namespace Features.PoiEyeModule {
    public sealed class PoiEyePlayerFinder : IPoiEyePlayerFinder {
        private readonly IPlayerBodyRegistry _playerBodyRegistry;

        public PoiEyePlayerFinder(IPlayerBodyRegistry playerBodyRegistry) =>
            _playerBodyRegistry = playerBodyRegistry;

        public bool TryFind(string playerId, out Transform followTarget) {
            followTarget = null;
            if (string.IsNullOrEmpty(playerId))
                return false;

            IReadOnlyList<PlayerLifeBody> bodies = _playerBodyRegistry.ClientBodies;
            for (int i = 0; i < bodies.Count; i++) {
                PlayerLifeBody body = bodies[i];
                if (body == null || body.Key.Id != playerId)
                    continue;

                followTarget = body.FollowTarget;
                return true;
            }

            return false;
        }
    }
}
