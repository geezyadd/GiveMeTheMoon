using System;
using Features.DirectorModule.Contracts;
using Features.WatcherModule.Configuration;
using Mirror;
using Zenject;
using Random = UnityEngine.Random;

namespace Features.WatcherModule.Server {
    // Server, the director's card "ship_watcher_thieves": a swarm of watchers flies at the cruising ship, gnaws its
    // rim and steals the contract's parcel. One swarm at a time; the card runs until the last watcher is gone.
    public sealed class WatcherThreatHandler : IThreatHandler, IInitializable, IDisposable {
        public const string THREAT_ID = "ship_watcher_thieves";

        private readonly IThreatRegistry _threatRegistry;
        private readonly IWatcherShipSenses _watcherShipSenses;
        private readonly IWatcherSpawnService _watcherSpawnService;
        private readonly WatcherSwarmModel _watcherSwarmModel;
        private readonly WatcherConfiguration _watcherConfiguration;
        private IDisposable _registration;

        public WatcherThreatHandler(IThreatRegistry threatRegistry, IWatcherShipSenses watcherShipSenses, IWatcherSpawnService watcherSpawnService,
                                    WatcherSwarmModel watcherSwarmModel, WatcherConfiguration watcherConfiguration) {
            _threatRegistry = threatRegistry;
            _watcherShipSenses = watcherShipSenses;
            _watcherSpawnService = watcherSpawnService;
            _watcherSwarmModel = watcherSwarmModel;
            _watcherConfiguration = watcherConfiguration;
        }

        public void Initialize() =>
            _registration = _threatRegistry.Register(THREAT_ID, this);

        public void Dispose() =>
            _registration?.Dispose();

        public bool CanStart(in ThreatContext context) =>
            NetworkServer.active && _watcherConfiguration.Prefab != null && _watcherShipSenses.IsCruising && _watcherSwarmModel.Count == 0;

        public IThreatRun Start(in ThreatContext context) {
            if (CanStart(context) == false)
                return FinishedThreatRun.Failed;

            int count = Random.Range(_watcherConfiguration.SwarmSizeMin, Math.Max(_watcherConfiguration.SwarmSizeMin, _watcherConfiguration.SwarmSizeMax) + 1);
            return _watcherSpawnService.ServerSpawnSwarm(count) ? new WatcherThreatRun(_watcherSwarmModel) : FinishedThreatRun.Failed;
        }
    }
}
