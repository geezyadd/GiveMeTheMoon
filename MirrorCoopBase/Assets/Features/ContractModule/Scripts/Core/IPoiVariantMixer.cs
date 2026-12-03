using System;
using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Core {
    public interface IPoiVariantMixer {
        // Count variants from the weighted pool, only those available for the conditions, under the mixing rules while
        // they can fill the count, in a random order; fewer only when no variant of the pool is available.
        public List<PoiVariantDefinition> Mix(
            IReadOnlyList<ContractWeightedEntry<PoiVariantDefinition>> pool,
            PoiMixingRules rules,
            int count,
            PoiMixingConditions conditions,
            Random random);
    }
}
