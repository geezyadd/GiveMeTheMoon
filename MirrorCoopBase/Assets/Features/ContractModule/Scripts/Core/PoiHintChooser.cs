using System;
using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Core {
    // Picks a point's hint by weight, preferring one the contract has not laid out yet, so three points of one pool
    // show three different hints while the pool has them.
    public sealed class PoiHintChooser : IPoiHintChooser {
        private readonly IContractWeightedPicker _contractWeightedPicker;

        public PoiHintChooser(IContractWeightedPicker contractWeightedPicker) =>
            _contractWeightedPicker = contractWeightedPicker;

        public HintDefinition Choose(HintPoolDefinition pool, ICollection<HintDefinition> used, Random random) {
            IReadOnlyList<ContractWeightedEntry<HintDefinition>> hints = pool.Hints;
            bool[] isAllowed = new bool[hints.Count];
            for (int i = 0; i < hints.Count; i++)
                isAllowed[i] = hints[i].Item != null && used.Contains(hints[i].Item) == false;

            int index = _contractWeightedPicker.PickIndex(hints, isAllowed, random);
            if (index < 0) {
                for (int i = 0; i < hints.Count; i++)
                    isAllowed[i] = hints[i].Item != null;

                index = _contractWeightedPicker.PickIndex(hints, isAllowed, random);
            }

            return index >= 0 ? hints[index].Item : null;
        }
    }
}
