using Features.PirateModule.Core;
using Mirror;
using Zenject;

namespace Features.PirateModule.Systems {
    // Server, every tick: the pirates of an island that sleeps or is gone go too. The lobby's go with its scene, a point of
    // interest's platform is destroyed alone; on a tick, never while Mirror is taking its objects down.
    public sealed class PirateCleanupSystem : ITickable {
        private readonly IPirateSpawnService _pirateSpawnService;

        public PirateCleanupSystem(IPirateSpawnService pirateSpawnService) =>
            _pirateSpawnService = pirateSpawnService;

        public void Tick() {
            if (NetworkServer.active)
                _pirateSpawnService.ServerRemoveWithoutIsland();
        }
    }
}
