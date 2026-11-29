using System;
using Features.PirateModule.Configuration;
using Game.Connection;
using Mirror;
using Zenject;

namespace Features.PirateModule.Systems {
    // Registers the pirate prefab with the Mirror client on every client start (Mirror clears its prefabs on shutdown),
    // so a client can show the pirates the server spawns.
    public sealed class PiratePrefabRegistrationSystem : IInitializable, IDisposable {
        private readonly ConnectionNetworkEvents _connectionNetworkEvents;
        private readonly PirateConfiguration _pirateConfiguration;

        public PiratePrefabRegistrationSystem(ConnectionNetworkEvents connectionNetworkEvents, PirateConfiguration pirateConfiguration) {
            _connectionNetworkEvents = connectionNetworkEvents;
            _pirateConfiguration = pirateConfiguration;
        }

        public void Initialize() =>
            _connectionNetworkEvents.ClientStarted += OnClientStarted;

        public void Dispose() =>
            _connectionNetworkEvents.ClientStarted -= OnClientStarted;

        private void OnClientStarted() {
            NetworkIdentity identity = _pirateConfiguration.Prefab;
            if (NetworkClient.prefabs.ContainsKey(identity.assetId) == false)
                NetworkClient.RegisterPrefab(identity.gameObject);
        }
    }
}
