using System;
using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Core {
    // Picks a contract's regular POI variants: first one of the guaranteed variants (if any), then the rest by weight,
    // with no variant past its limit (once when repeats are forbidden, else the max per variant), then shuffles them
    // so the guaranteed one is not always first.
    public sealed class PoiVariantMixer : IPoiVariantMixer {
        private const int NO_LIMIT = int.MaxValue;
        private const int ONCE = 1;

        private readonly IContractWeightedPicker _contractWeightedPicker;

        public PoiVariantMixer(IContractWeightedPicker contractWeightedPicker) =>
            _contractWeightedPicker = contractWeightedPicker;

        public List<PoiVariantDefinition> Mix(
            IReadOnlyList<ContractWeightedEntry<PoiVariantDefinition>> pool,
            PoiMixingRules rules,
            int count,
            Random random) {
            List<PoiVariantDefinition> picked = new(count);
            int[] uses = new int[pool.Count];
            bool[] isAllowed = new bool[pool.Count];
            int limit = ReadLimit(rules);
            if (rules.GuaranteedVariants.Count > 0 && count > 0) {
                MarkGuaranteed(pool, rules, uses, limit, isAllowed);
                TryPick(pool, uses, isAllowed, random, picked);
            }

            while (picked.Count < count) {
                MarkUnderLimit(uses, limit, isAllowed);
                if (TryPick(pool, uses, isAllowed, random, picked) == false)
                    break;
            }

            Shuffle(picked, random);
            return picked;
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
            int[] uses,
            int limit,
            bool[] isAllowed) {
            for (int i = 0; i < pool.Count; i++)
                isAllowed[i] = uses[i] < limit && IsGuaranteed(rules.GuaranteedVariants, pool[i].Item);
        }

        private static void MarkUnderLimit(int[] uses, int limit, bool[] isAllowed) {
            for (int i = 0; i < uses.Length; i++)
                isAllowed[i] = uses[i] < limit;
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
