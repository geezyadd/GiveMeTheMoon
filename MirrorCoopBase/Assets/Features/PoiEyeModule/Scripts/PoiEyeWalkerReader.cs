using System.Collections.Generic;
using Features.PlayerLifeModule.Scripts;
using Features.PoiEyeModule.Core;
using Features.PoiPathModule;
using Features.PoiPathModule.Core;

namespace Features.PoiEyeModule {
    // Server: turns what the path saw of each player's body (the server's own copy of it, never the client's word)
    // into what the eye needs: the mark, knocked down, on the path or on its bridge and finish, and the place.
    public sealed class PoiEyeWalkerReader : IPoiEyeWalkerReader {
        private readonly IPlayerBodyRegistry _playerBodyRegistry;

        public PoiEyeWalkerReader(IPlayerBodyRegistry playerBodyRegistry) =>
            _playerBodyRegistry = playerBodyRegistry;

        public void Read(PoiPath path, List<PoiEyeWalker> walkers) {
            walkers.Clear();
            IReadOnlyList<PlayerLifeBody> bodies = _playerBodyRegistry.ServerBodies;
            for (int i = 0; i < bodies.Count; i++) {
                PlayerLifeBody body = bodies[i];
                if (body == null || path.TryGetObservation(body.Key, out PoiPathObservation observation) == false)
                    continue;

                path.TryGetWalker(body.Key, out PoiPathWalkerState state);
                walkers.Add(Create(path.Shape, body.Key.Id ?? string.Empty, observation, state.HasMark));
            }
        }

        private static PoiEyeWalker Create(IPoiPathShape shape, string id, PoiPathObservation observation, bool hasMark) {
            bool isOnPath = shape.IsInZone(observation.Local);
            bool isOnBridge = isOnPath && shape.TryGetSection(observation.Local, out int section, out float _) && section != PoiPathSections.START;
            return new PoiEyeWalker(id, observation.IsAlive && observation.IsDrifting == false, observation.IsKnockedDown, hasMark, isOnPath, isOnBridge,
                observation.Local);
        }
    }
}
