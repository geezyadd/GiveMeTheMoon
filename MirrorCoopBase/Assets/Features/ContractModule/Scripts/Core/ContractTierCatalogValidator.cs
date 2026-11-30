using System;
using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Network;
using Features.GrabModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.ContractModule.Scripts.Core {
    // The one startup check of the contract data: every tier, contract, POI variant, slot rule, entity, objective,
    // hint, parcel and delivery target reachable from the catalog is set, has a unique id and a positive weight, and
    // every mixing rule can be met, and every parcel is a Mirror prefab with a Grabbable and a ContractParcel. The
    // hint icon and prefab and an entity's prefab may stay empty.
    public sealed class ContractTierCatalogValidator : IInitializable {
        private const int FIRST_LOOP_INDEX = 0;

        private readonly ContractTierCatalog _contractTierCatalog;
        private readonly ContractPoiDataValidator _contractPoiDataValidator;

        private string Owner =>
            _contractTierCatalog.name;

        public ContractTierCatalogValidator(ContractTierCatalog contractTierCatalog, ContractPoiDataValidator contractPoiDataValidator) {
            _contractTierCatalog = contractTierCatalog;
            _contractPoiDataValidator = contractPoiDataValidator;
        }

        public void Initialize() {
            ContractAssetIds ids = new();
            HashSet<int> minLoopIndices = new();
            for (int i = 0; i < _contractTierCatalog.Tiers.Count; i++)
                ValidateTier(_contractTierCatalog.Tiers[i], i, minLoopIndices, ids);

            if (minLoopIndices.Contains(FIRST_LOOP_INDEX) == false)
                throw new InvalidOperationException($"{Owner}: no tier starts at loop {FIRST_LOOP_INDEX}, so the first run would get no board.");
        }

        private void ValidateTier(ContractTierDefinition tier, int index, HashSet<int> minLoopIndices, ContractAssetIds ids) {
            if (tier == null)
                throw new InvalidOperationException($"{Owner}: tier {index} is empty.");

            if (minLoopIndices.Add(tier.MinLoopIndex) == false)
                throw new InvalidOperationException($"{Owner}: two tiers start at loop {tier.MinLoopIndex}.");

            if (tier.OfferCount.Min < 1 || tier.OfferCount.Max < tier.OfferCount.Min)
                throw new InvalidOperationException($"{Owner}: tier {index} has the offer count {tier.OfferCount.Min}-{tier.OfferCount.Max}.");

            if (tier.RewardMultiplier <= 0f)
                throw new InvalidOperationException($"{Owner}: tier {index} has the reward multiplier {tier.RewardMultiplier}.");

            if (tier.Contracts.Count < tier.OfferCount.Min)
                throw new InvalidOperationException($"{Owner}: tier {index} has {tier.Contracts.Count} contracts for at least {tier.OfferCount.Min} different offers.");

            for (int i = 0; i < tier.Contracts.Count; i++)
                ValidateContractEntry(tier.Contracts[i], index, i, ids);
        }

        private void ValidateContractEntry(ContractWeightedEntry<ContractDefinition> entry, int tierIndex, int index, ContractAssetIds ids) {
            if (entry == null || entry.Item == null)
                throw new InvalidOperationException($"{Owner}: tier {tierIndex} contract {index} is empty.");

            if (entry.Weight <= 0f)
                throw new InvalidOperationException($"{Owner}: tier {tierIndex} gives {entry.Item.name} the weight {entry.Weight}.");

            if (ids.Register(entry.Item, entry.Item.Id, Owner))
                ValidateContract(entry.Item, ids);
        }

        // The parcel is spawned by the server, registered on every client and carried in the hands.
        private static void ValidateParcel(ParcelDefinition parcel, string owner) {
            GameObject prefab = parcel.Prefab;
            if (prefab == null || prefab.GetComponent<NetworkIdentity>() == null || prefab.GetComponent<Grabbable>() == null
                || prefab.GetComponent<ContractParcel>() == null)
                throw new InvalidOperationException($"{owner}: the parcel {parcel.name} must be a prefab with a NetworkIdentity, a Grabbable and a ContractParcel at its root.");
        }

        private void ValidateContract(ContractDefinition contract, ContractAssetIds ids) {
            string owner = $"{Owner}/{contract.name}";
            if (string.IsNullOrEmpty(contract.DisplayName))
                throw new InvalidOperationException($"{owner}: no display name.");

            if (contract.Reward < 0)
                throw new InvalidOperationException($"{owner}: the reward {contract.Reward} is negative.");

            if (contract.RegularPoiCount.Min < 1 || contract.RegularPoiCount.Max < contract.RegularPoiCount.Min)
                throw new InvalidOperationException($"{owner}: the regular POI count {contract.RegularPoiCount.Min}-{contract.RegularPoiCount.Max}.");

            if (contract.Parcel == null || contract.DeliveryTarget == null || contract.ParcelPointVariant == null)
                throw new InvalidOperationException($"{owner}: the parcel, the delivery target and the parcel point variant must be set.");

            if (contract.ObservatoryCount > 0 && contract.ObservatoryVariant == null)
                throw new InvalidOperationException($"{owner}: {contract.ObservatoryCount} observatories without their variant.");

            _contractPoiDataValidator.ValidatePool(contract, owner, ids);
            if (contract.ObservatoryVariant != null)
                _contractPoiDataValidator.ValidateVariant(contract.ObservatoryVariant, owner, ids);

            _contractPoiDataValidator.ValidateVariant(contract.ParcelPointVariant, owner, ids);
            ids.Register(contract.Parcel, contract.Parcel.Id, owner);
            ValidateParcel(contract.Parcel, owner);
            ids.Register(contract.DeliveryTarget, contract.DeliveryTarget.Id, owner);
        }
    }
}
