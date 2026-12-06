using System;
using Features.WatcherModule.Configuration;
using Game.Connection;
using Mirror;
using Zenject;

namespace Features.WatcherModule.Systems {
    // Registers the watcher prefab with the Mirror client on every client start (Mirror clears its prefabs on
    // shutdown), so a client can show the watchers the server spawns.
    public sealed class WatcherPrefabRegistrationSystem : IInitializable, IDisposable {
        private readonly ConnectionNetworkEvents _connectionNetworkEvents;
        private readonly WatcherConfiguration _watcherConfiguration;

        public WatcherPrefabRegistrationSystem(ConnectionNetworkEvents connectionNetworkEvents, WatcherConfiguration watcherConfiguration) {
            _connectionNetworkEvents = connectionNetworkEvents;
            _watcherConfiguration = watcherConfiguration;
        }

        public void Initialize() =>
            _connectionNetworkEvents.ClientStarted += OnClientStarted;

        public void Dispose() =>
            _connectionNetworkEvents.ClientStarted -= OnClientStarted;

        private void OnClientStarted() {
            NetworkIdentity identity = _watcherConfiguration.Prefab;
            if (NetworkClient.prefabs.ContainsKey(identity.assetId) == false)
                NetworkClient.RegisterPrefab(identity.gameObject);
        }
    }
}
