using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;
using UnityEngine;
using Random = System.Random;

namespace Features.ContractModule.Scripts.Core {
    // Picks a contract's regular POI variants among those available for the conditions (live players, flight of the
    // run): first one of the guaranteed variants (if one is available), then the rest by weight, a variant not used yet
    // first, then repeats under the limit (once when repeats are forbidden, else the max per variant), and past the
    // limit (with a warning) only when the available variants cannot fill the count otherwise; then shuffles them so
    // the guaranteed one is not always first. An unavailable variant never comes up.
    public sealed class PoiVariantMixer : IPoiVariantMixer {
        private const int NO_LIMIT = int.MaxValue;
        private const int ONCE = 1;
        private const string OVER_LIMIT_WARNING = "[Contract] Not enough POI variants for {0} points under the mixing limit: a variant comes up more often than allowed.";

        private readonly IContractWeightedPicker _contractWeightedPicker;
        private readonly IPoiVariantAvailabilityRule _poiVariantAvailabilityRule;

        public PoiVariantMixer(IContractWeightedPicker contractWeightedPicker, IPoiVariantAvailabilityRule poiVariantAvailabilityRule) {
            _contractWeightedPicker = contractWeightedPicker;
            _poiVariantAvailabilityRule = poiVariantAvailabilityRule;
        }

        public List<PoiVariantDefinition> Mix(
            IReadOnlyList<ContractWeightedEntry<PoiVariantDefinition>> pool,
            PoiMixingRules rules,
            int count,
            PoiMixingConditions conditions,
            Random random) {
            List<PoiVariantDefinition> picked = new(count);
            int[] uses = new int[pool.Count];
            bool[] isAvailable = MarkAvailable(pool, conditions);
            bool[] isAllowed = new bool[pool.Count];
            int limit = ReadLimit(rules);
            if (rules.GuaranteedVariants.Count > 0 && count > 0) {
                MarkGuaranteed(pool, rules, isAvailable, isAllowed);
                TryPick(pool, uses, isAllowed, random, picked);
            }

            bool isOverLimit = false;
            while (picked.Count < count) {
                if (TryPickUnused(pool, uses, isAvailable, isAllowed, random, picked)
                    || TryPickUnderLimit(pool, uses, isAvailable, isAllowed, limit, random, picked))
                    continue;

                if (TryPick(pool, uses, isAvailable, random, picked) == false)
                    break;

                isOverLimit = true;
            }

            if (isOverLimit)
                Debug.LogWarning(string.Format(OVER_LIMIT_WARNING, count));

            Shuffle(picked, random);
            return picked;
        }

        private bool[] MarkAvailable(IReadOnlyList<ContractWeightedEntry<PoiVariantDefinition>> pool, PoiMixingConditions conditions) {
            bool[] isAvailable = new bool[pool.Count];
            for (int i = 0; i < pool.Count; i++)
                isAvailable[i] = _poiVariantAvailabilityRule.IsAvailable(pool[i].Item, conditions);

            return isAvailable;
        }

        private bool TryPickUnused(
            IReadOnlyList<ContractWeightedEntry<PoiVariantDefinition>> pool,
            int[] uses,
            bool[] isAvailable,
            bool[] isAllowed,
            Random random,
            List<PoiVariantDefinition> picked) {
            for (int i = 0; i < uses.Length; i++)
                isAllowed[i] = isAvailable[i] && uses[i] == 0;

            return TryPick(pool, uses, isAllowed, random, picked);
        }

        private bool TryPickUnderLimit(
            IReadOnlyList<ContractWeightedEntry<PoiVariantDefinition>> pool,
            int[] uses,
            bool[] isAvailable,
            bool[] isAllowed,
            int limit,
            Random random,
            List<PoiVariantDefinition> picked) {
            for (int i = 0; i < uses.Length; i++)
                isAllowed[i] = isAvailable[i] && uses[i] < limit;

            return TryPick(pool, uses, isAllowed, random, picked);
        }

        private bool TryPick(
            IReadOnlyList<ContractWeightedEntry<PoiVariantDefinition>> pool,
            int[] uses,
            bool[] isAllowed,
            Random random,
            List<PoiVariantDefinition> picked) {
            int index = _contractWeightedPicker.PickIndex(pool, isAllowed, random);
            if (index < 0)
                return false;

            uses[index] += 1;
            picked.Add(pool[index].Item);
            return true;
        }

        private static int ReadLimit(PoiMixingRules rules) {
            if (rules.IsRepeatForbidden)
                return ONCE;

            return rules.MaxPerVariant > 0 ? rules.MaxPerVariant : NO_LIMIT;
        }

        private static void MarkGuaranteed(
            IReadOnlyList<ContractWeightedEntry<PoiVariantDefinition>> pool,
            PoiMixingRules rules,
            bool[] isAvailable,
            bool[] isAllowed) {
            for (int i = 0; i < pool.Count; i++)
                isAllowed[i] = isAvailable[i] && IsGuaranteed(rules.GuaranteedVariants, pool[i].Item);
        }

        private static bool IsGuaranteed(IReadOnlyList<PoiVariantDefinition> guaranteed, PoiVariantDefinition variant) {
            for (int i = 0; i < guaranteed.Count; i++) {
                if (guaranteed[i] == variant)
                    return true;
            }

            return false;
        }

        private static void Shuffle(List<PoiVariantDefinition> picked, Random random) {
            for (int i = picked.Count - 1; i > 0; i--) {
                int other = random.Next(i + 1);
                (picked[i], picked[other]) = (picked[other], picked[i]);
            }
        }
    }
}
