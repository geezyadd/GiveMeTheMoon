using System;
using Features.TraderModule.Scripts.Configuration;
using Game.Connection;
using Mirror;
using Zenject;

namespace Features.TraderModule.Scripts.Systems {
    // Registers the trader's island prefab with the Mirror client on every client start (Mirror clears its prefabs on
    // shutdown), so a client can show the island the server spawns.
    public sealed class TraderPrefabRegistrationSystem : IInitializable, IDisposable {
        private readonly ConnectionNetworkEvents _connectionNetworkEvents;
        private readonly TraderConfiguration _traderConfiguration;

        public TraderPrefabRegistrationSystem(ConnectionNetworkEvents connectionNetworkEvents, TraderConfiguration traderConfiguration) {
            _connectionNetworkEvents = connectionNetworkEvents;
            _traderConfiguration = traderConfiguration;
        }

        public void Initialize() =>
            _connectionNetworkEvents.ClientStarted += OnClientStarted;

        public void Dispose() =>
            _connectionNetworkEvents.ClientStarted -= OnClientStarted;

        private void OnClientStarted() {
            NetworkIdentity identity = _traderConfiguration.PlatformPrefab;
            if (NetworkClient.prefabs.ContainsKey(identity.assetId) == false)
                NetworkClient.RegisterPrefab(identity.gameObject);
        }
    }
}
