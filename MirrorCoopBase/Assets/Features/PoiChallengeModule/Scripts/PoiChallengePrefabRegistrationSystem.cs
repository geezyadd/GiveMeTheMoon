using System;
using Game.Connection;
using Mirror;
using Zenject;

namespace Features.PoiChallengeModule {
    // Registers the lobby domes' test item with the Mirror client on every client start (Mirror clears its prefabs on
    // shutdown), before any spawn message, so a client and a late joiner can show the item the server spawns.
    public sealed class PoiChallengePrefabRegistrationSystem : IInitializable, IDisposable {
        private readonly ConnectionNetworkEvents _connectionNetworkEvents;
        private readonly PoiChallengeConfiguration _poiChallengeConfiguration;

        public PoiChallengePrefabRegistrationSystem(ConnectionNetworkEvents connectionNetworkEvents, PoiChallengeConfiguration poiChallengeConfiguration) {
            _connectionNetworkEvents = connectionNetworkEvents;
            _poiChallengeConfiguration = poiChallengeConfiguration;
        }

        public void Initialize() =>
            _connectionNetworkEvents.ClientStarted += OnClientStarted;

        public void Dispose() =>
            _connectionNetworkEvents.ClientStarted -= OnClientStarted;

        private void OnClientStarted() {
            NetworkIdentity identity = _poiChallengeConfiguration.TestItemPrefab;
            if (NetworkClient.prefabs.ContainsKey(identity.assetId) == false)
                NetworkClient.RegisterPrefab(identity.gameObject);
        }
    }
}
