using System;
using Game.Connection;
using Mirror;
using Zenject;

namespace Features.PoiFakeCardsModule {
    // Registers the fake card with the Mirror client on every client start (Mirror clears its prefabs on shutdown),
    // before any spawn message, so a client and a late joiner can show the fakes the server makes.
    public sealed class PoiFakeCardsPrefabRegistrationSystem : IInitializable, IDisposable {
        private readonly ConnectionNetworkEvents _connectionNetworkEvents;
        private readonly PoiFakeCardsConfiguration _poiFakeCardsConfiguration;

        public PoiFakeCardsPrefabRegistrationSystem(ConnectionNetworkEvents connectionNetworkEvents, PoiFakeCardsConfiguration poiFakeCardsConfiguration) {
            _connectionNetworkEvents = connectionNetworkEvents;
            _poiFakeCardsConfiguration = poiFakeCardsConfiguration;
        }

        public void Initialize() =>
            _connectionNetworkEvents.ClientStarted += OnClientStarted;

        public void Dispose() =>
            _connectionNetworkEvents.ClientStarted -= OnClientStarted;

        private void OnClientStarted() {
            NetworkIdentity identity = _poiFakeCardsConfiguration.FakeCardPrefab;
            if (NetworkClient.prefabs.ContainsKey(identity.assetId) == false)
                NetworkClient.RegisterPrefab(identity.gameObject);
        }
    }
}
