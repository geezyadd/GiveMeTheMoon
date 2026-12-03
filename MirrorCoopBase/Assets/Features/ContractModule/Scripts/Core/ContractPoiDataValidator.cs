using System;
using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Network;
using Mirror;
using UnityEngine;

namespace Features.ContractModule.Scripts.Core {
    // The POI side of the contract data check: a contract's variant pool and mixing rules, each variant, its slot
    // rules and entities, its objective and the objective's hints.
    public sealed class ContractPoiDataValidator {
        public void ValidatePool(ContractDefinition contract, string owner, ContractAssetIds ids) {
            if (contract.PoiVariants.Count == 0)
                throw new InvalidOperationException($"{owner}: the POI variant pool is empty.");

            for (int i = 0; i < contract.PoiVariants.Count; i++) {
                ContractWeightedEntry<PoiVariantDefinition> entry = contract.PoiVariants[i];
                if (entry == null || entry.Item == null || entry.Weight <= 0f)
                    throw new InvalidOperationException($"{owner}: POI variant entry {i} is empty or has no weight.");

                ValidateVariant(entry.Item, owner, ids);
            }

            ValidateGuaranteed(contract, owner);
            ValidateCapacity(contract, owner);
            ValidateAlwaysAvailable(contract, owner);
        }

        public void ValidateVariant(PoiVariantDefinition variant, string owner, ContractAssetIds ids) {
            if (ids.Register(variant, variant.Id, owner) == false)
                return;

            string variantOwner = $"{owner}/{variant.name}";
            if (variant.ZoneRadius <= 0f)
                throw new InvalidOperationException($"{variantOwner}: the zone radius must be above 0.");

            if (variant.Objective == null)
                throw new InvalidOperationException($"{variantOwner}: no objective.");

            if (variant.MinPlayers < 1 || variant.MinLoopIndex < 0)
                throw new InvalidOperationException($"{variantOwner}: the minimum players must be at least 1 and the first flight at least 0.");

            ValidatePlatform(variant, variantOwner);
            if (variant.SonarKind == null || variant.DoneSonarKind == null)
                throw new InvalidOperationException($"{variantOwner}: the open and the done sonar kinds must be set.");

            for (int i = 0; i < variant.SlotFillRules.Count; i++)
                ValidateSlotRule(variant.SlotFillRules[i], $"{variantOwner} slot rule {i}", ids);

            ValidateObjective(variant.Objective, variantOwner, ids);
        }

        // The platform is a Mirror prefab (spawned by the server, registered on every client) with the point's root.
        private static void ValidatePlatform(PoiVariantDefinition variant, string owner) {
            GameObject prefab = variant.PlatformPrefab;
            if (prefab == null || prefab.GetComponent<NetworkIdentity>() == null || prefab.GetComponent<ContractPoiPlatform>() == null)
                throw new InvalidOperationException($"{owner}: the platform must be a prefab with a NetworkIdentity and a ContractPoiPlatform at its root.");

            if (prefab.GetComponent<ContractPoiPlatform>().Area == null)
                throw new InvalidOperationException($"{owner}: the platform's ContractPoiPlatform has no overboard area.");

            ContractPoiPlatform platform = prefab.GetComponent<ContractPoiPlatform>();
            if (platform.HasRewardGate && platform.RewardGate == null)
                throw new InvalidOperationException($"{owner}: the platform's reward gate is not an IPoiRewardGate.");
        }

        private static void ValidateGuaranteed(ContractDefinition contract, string owner) {
            IReadOnlyList<PoiVariantDefinition> guaranteed = contract.MixingRules.GuaranteedVariants;
            for (int i = 0; i < guaranteed.Count; i++) {
                if (guaranteed[i] == null || IsInPool(contract.PoiVariants, guaranteed[i]) == false)
                    throw new InvalidOperationException($"{owner}: guaranteed variant {i} is empty or not in the pool.");
            }
        }

        private static void ValidateCapacity(ContractDefinition contract, string owner) {
            int distinct = CountDistinct(contract.PoiVariants);
            PoiMixingRules rules = contract.MixingRules;
            int perVariant = rules.IsRepeatForbidden ? 1 : rules.MaxPerVariant;
            if (perVariant > 0 && distinct * perVariant < contract.RegularPoiCount.Max)
                throw new InvalidOperationException($"{owner}: {distinct} variants at most {perVariant} times each cannot fill {contract.RegularPoiCount.Max} POIs.");
        }

        // One player on the first flight must always get a point, so the mixer never has nothing to pick from.
        private static void ValidateAlwaysAvailable(ContractDefinition contract, string owner) {
            for (int i = 0; i < contract.PoiVariants.Count; i++) {
                PoiVariantDefinition variant = contract.PoiVariants[i].Item;
                if (variant.MinPlayers == 1 && variant.MinLoopIndex == 0)
                    return;
            }

            throw new InvalidOperationException($"{owner}: no POI variant of the pool is open to one player on the first flight.");
        }

        private static void ValidateSlotRule(PoiSlotFillRule rule, string owner, ContractAssetIds ids) {
            if (rule == null || rule.SlotTag == null)
                throw new InvalidOperationException($"{owner}: empty or without a slot tag.");

            ids.Register(rule.SlotTag, rule.SlotTag.Id, owner);
            if (rule.Count.Max < rule.Count.Min || rule.Entities.Count == 0)
                throw new InvalidOperationException($"{owner}: the count {rule.Count.Min}-{rule.Count.Max} or no entities.");

            for (int i = 0; i < rule.Entities.Count; i++)
                ValidateEntity(rule.Entities[i], $"{owner} entity {i}", ids);
        }

        private static void ValidateEntity(PoiEntityDefinition entity, string owner, ContractAssetIds ids) {
            if (entity == null)
                throw new InvalidOperationException($"{owner}: empty.");

            if (ids.Register(entity, entity.Id, owner) == false)
                return;

            if (entity.Weight <= 0f || entity.Tags.Count == 0)
                throw new InvalidOperationException($"{owner}: {entity.name} needs a weight above 0 and at least one tag.");

            for (int i = 0; i < entity.Tags.Count; i++) {
                if (entity.Tags[i] == null)
                    throw new InvalidOperationException($"{owner}: {entity.name} has an empty tag {i}.");

                ids.Register(entity.Tags[i], entity.Tags[i].Id, owner);
            }
        }

        private static void ValidateObjective(PoiObjectiveDefinition objective, string owner, ContractAssetIds ids) {
            if (ids.Register(objective, objective.Id, owner) == false)
                return;

            if (objective is IHintPoolSource hintPoolSource)
                ValidateHintPool(hintPoolSource.HintPool, $"{owner}/{objective.name}", ids);
        }

        private static void ValidateHintPool(HintPoolDefinition pool, string owner, ContractAssetIds ids) {
            if (pool == null)
                throw new InvalidOperationException($"{owner}: no hint pool.");

            if (ids.Register(pool, pool.Id, owner) == false)
                return;

            if (pool.Hints.Count == 0)
                throw new InvalidOperationException($"{owner}: the hint pool {pool.name} is empty.");

            for (int i = 0; i < pool.Hints.Count; i++) {
                ContractWeightedEntry<HintDefinition> entry = pool.Hints[i];
                if (entry == null || entry.Item == null || entry.Weight <= 0f)
                    throw new InvalidOperationException($"{owner}: hint entry {i} of {pool.name} is empty or has no weight.");

                if (ids.Register(entry.Item, entry.Item.Id, owner) && string.IsNullOrEmpty(entry.Item.Text))
                    throw new InvalidOperationException($"{owner}: the hint {entry.Item.name} has no text.");
            }
        }

        private static bool IsInPool(IReadOnlyList<ContractWeightedEntry<PoiVariantDefinition>> pool, PoiVariantDefinition variant) {
            for (int i = 0; i < pool.Count; i++) {
                if (pool[i].Item == variant)
                    return true;
            }

            return false;
        }

        private static int CountDistinct(IReadOnlyList<ContractWeightedEntry<PoiVariantDefinition>> pool) {
            HashSet<PoiVariantDefinition> distinct = new();
            for (int i = 0; i < pool.Count; i++)
                distinct.Add(pool[i].Item);

            return distinct.Count;
        }
    }
}
