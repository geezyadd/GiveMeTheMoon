using System;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using Game.Connection;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.ContractModule.Scripts.Systems {
    // Registers every POI variant's platform prefab, the prefabs of the entities its slots may hold and every contract's
    // parcel prefab with the Mirror client on every client start (Mirror clears its prefabs on shutdown), so a client
    // can show what the server spawns for the contracts.
    public sealed class ContractPoiPrefabRegistrationSystem : IInitializable, IDisposable {
        private readonly ConnectionNetworkEvents _connectionNetworkEvents;
        private readonly IPoiVariantLookup _poiVariantLookup;
        private readonly ContractTierCatalog _contractTierCatalog;

        public ContractPoiPrefabRegistrationSystem(ConnectionNetworkEvents connectionNetworkEvents, IPoiVariantLookup poiVariantLookup,
                                                   ContractTierCatalog contractTierCatalog) {
            _connectionNetworkEvents = connectionNetworkEvents;
            _poiVariantLookup = poiVariantLookup;
            _contractTierCatalog = contractTierCatalog;
        }

        public void Initialize() =>
            _connectionNetworkEvents.ClientStarted += OnClientStarted;

        public void Dispose() =>
            _connectionNetworkEvents.ClientStarted -= OnClientStarted;

        private void OnClientStarted() {
            foreach (PoiVariantDefinition variant in _poiVariantLookup.AllVariants) {
                Register(variant.PlatformPrefab);
                foreach (PoiSlotFillRule rule in variant.SlotFillRules) {
                    foreach (PoiEntityDefinition entity in rule.Entities)
                        Register(entity != null ? entity.Prefab : null);
                }
            }

            foreach (ContractTierDefinition tier in _contractTierCatalog.Tiers) {
                foreach (ContractWeightedEntry<ContractDefinition> entry in tier.Contracts)
                    Register(entry.Item != null && entry.Item.Parcel != null ? entry.Item.Parcel.Prefab : null);
            }
        }

        private static void Register(GameObject prefab) {
            if (prefab != null && prefab.TryGetComponent(out NetworkIdentity identity) && NetworkClient.prefabs.ContainsKey(identity.assetId) == false)
                NetworkClient.RegisterPrefab(prefab);
        }
    }
}
