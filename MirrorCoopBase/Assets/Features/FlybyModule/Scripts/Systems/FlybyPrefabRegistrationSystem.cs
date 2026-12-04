using System;
using Features.FlybyModule.Scripts.Configuration;
using Game.Connection;
using Mirror;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace Features.FlybyModule.Scripts.Systems {
    // Registers the passing ships' prefabs with the Mirror client on every client start (Mirror clears its prefabs on
    // shutdown). A remote client builds its copy through the container, so the copy gets the ship's position source.
    public sealed class FlybyPrefabRegistrationSystem : IInitializable, IDisposable {
        private readonly ConnectionNetworkEvents _connectionNetworkEvents;
        private readonly FlybyConfiguration _flybyConfiguration;
        private readonly IInstantiator _instantiator;

        public FlybyPrefabRegistrationSystem(ConnectionNetworkEvents connectionNetworkEvents, FlybyConfiguration flybyConfiguration,
                                             IInstantiator instantiator) {
            _connectionNetworkEvents = connectionNetworkEvents;
            _flybyConfiguration = flybyConfiguration;
            _instantiator = instantiator;
        }

        public void Initialize() =>
            _connectionNetworkEvents.ClientStarted += OnClientStarted;

        public void Dispose() =>
            _connectionNetworkEvents.ClientStarted -= OnClientStarted;

        private void OnClientStarted() {
            foreach (NetworkIdentity identity in _flybyConfiguration.ShipPrefabs) {
                if (NetworkClient.prefabs.ContainsKey(identity.assetId) == false)
                    NetworkClient.RegisterPrefab(identity.gameObject, message => Spawn(identity, message), Unspawn);
            }
        }

        private GameObject Spawn(NetworkIdentity prefab, SpawnMessage message) =>
            _instantiator.InstantiatePrefab(prefab.gameObject, message.position, message.rotation, null);

        private static void Unspawn(GameObject instance) =>
            Object.Destroy(instance);
    }
}
