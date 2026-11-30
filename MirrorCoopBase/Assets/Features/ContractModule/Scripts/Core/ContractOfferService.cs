using System;
using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Scripts.Configurations;
using UnityEngine;
using Random = System.Random;

namespace Features.ContractModule.Scripts.Core {
    // Rolls the board of one station visit from the run seed and the loop index: the run's tier, how many offers,
    // which contracts (never the same one twice), their reward on this tier and the POI count and seed of each.
    public sealed class ContractOfferService : IContractOfferService {
        // A fixed mix (not HashCode.Combine, which changes per process), so every peer and every call agree.
        private const int SEED_PRIME = 486187739;
        private const int LOOP_PRIME = 16777619;

        private readonly IContractTierSelector _contractTierSelector;
        private readonly IContractWeightedPicker _contractWeightedPicker;

        public ContractOfferService(IContractTierSelector contractTierSelector, IContractWeightedPicker contractWeightedPicker) {
            _contractTierSelector = contractTierSelector;
            _contractWeightedPicker = contractWeightedPicker;
        }

        public List<ContractOffer> CreateOffers(int runSeed, int loopIndex) {
            List<ContractOffer> offers = new();
            if (_contractTierSelector.TrySelectTier(loopIndex, out ContractTierDefinition tier) == false)
                return offers;

            Random random = new(MixSeed(runSeed, loopIndex));
            int count = RollCount(tier.OfferCount, random);
            bool[] isAllowed = CreateAllowed(tier.Contracts.Count);
            for (int i = 0; i < count; i++) {
                int index = _contractWeightedPicker.PickIndex(tier.Contracts, isAllowed, random);
                if (index < 0)
                    break;

                isAllowed[index] = false;
                offers.Add(CreateOffer(tier.Contracts[index].Item, tier.RewardMultiplier, random));
            }

            return offers;
        }

        private static ContractOffer CreateOffer(ContractDefinition contract, float rewardMultiplier, Random random) =>
            new(
                contract.Id,
                (long)Math.Round(contract.Reward * (double)rewardMultiplier),
                RollCount(contract.RegularPoiCount, random),
                random.Next());

        private static int RollCount(ContractCountRange range, Random random) =>
            random.Next(range.Min, Mathf.Max(range.Min, range.Max) + 1);

        private static bool[] CreateAllowed(int count) {
            bool[] isAllowed = new bool[count];
            for (int i = 0; i < count; i++)
                isAllowed[i] = true;

            return isAllowed;
        }

        private static int MixSeed(int runSeed, int loopIndex) =>
            unchecked(runSeed * SEED_PRIME + loopIndex * LOOP_PRIME);
    }
}
