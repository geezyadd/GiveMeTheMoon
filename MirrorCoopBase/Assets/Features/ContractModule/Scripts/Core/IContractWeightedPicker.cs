using System;
using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Core {
    public interface IContractWeightedPicker {
        // The index of an allowed item with a positive weight, picked by weight; -1 when there is none.
        public int PickIndex<T>(IReadOnlyList<T> items, IReadOnlyList<bool> isAllowed, Random random) where T : IContractWeighted;
    }
}
