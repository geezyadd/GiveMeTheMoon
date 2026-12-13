using System;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Generated;
using Features.WatcherModule.Server;
using Mirror;
using Zenject;

namespace Features.WatcherModule.Systems {
    // Server: the watchers live only while the ship cruises; once it leaves the cruise (landing, a wreck, the end of
    // the run) every watcher is removed with whatever it carries let go.
    public sealed class WatcherCleanupSystem : IInitializable, IDisposable {
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly IWatcherSpawnService _watcherSpawnService;

        public WatcherCleanupSystem(IReadOnlyShipRunModel shipRunModel, IWatcherSpawnService watcherSpawnService) {
            _shipRunModel = shipRunModel;
            _watcherSpawnService = watcherSpawnService;
        }

        public void Initialize() =>
            _shipRunModel.OnPhaseChanged += OnPhaseChanged;

        public void Dispose() =>
            _shipRunModel.OnPhaseChanged -= OnPhaseChanged;

        private void OnPhaseChanged() {
            if (NetworkServer.active && _shipRunModel.Phase != ShipRunPhase.Cruise)
                _watcherSpawnService.ServerRemoveAll();
        }
    }
}
