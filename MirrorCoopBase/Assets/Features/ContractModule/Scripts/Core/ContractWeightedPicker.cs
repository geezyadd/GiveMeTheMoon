using System;
using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Core {
    // Every weighted roll of the contracts: one draw from the random sequence over the running weights of the
    // allowed items, so the same sequence always gives the same pick.
    public sealed class ContractWeightedPicker : IContractWeightedPicker {
        private const int NONE = -1;

        public int PickIndex<T>(IReadOnlyList<T> items, IReadOnlyList<bool> isAllowed, Random random) where T : IContractWeighted {
            double total = SumAllowedWeights(items, isAllowed);
            if (total <= 0d)
                return NONE;

            double roll = random.NextDouble() * total;
            int lastAllowed = NONE;
            for (int i = 0; i < items.Count; i++) {
                if (IsCandidate(items[i], isAllowed[i]) == false)
                    continue;

                lastAllowed = i;
                roll -= items[i].Weight;
                if (roll < 0d)
                    return i;
            }

            return lastAllowed;
        }

        private static double SumAllowedWeights<T>(IReadOnlyList<T> items, IReadOnlyList<bool> isAllowed) where T : IContractWeighted {
            double total = 0d;
            for (int i = 0; i < items.Count; i++) {
                if (IsCandidate(items[i], isAllowed[i]))
                    total += items[i].Weight;
            }

            return total;
        }

        private static bool IsCandidate<T>(T item, bool isAllowed) where T : IContractWeighted =>
            isAllowed && item.Weight > 0f;
    }
}
