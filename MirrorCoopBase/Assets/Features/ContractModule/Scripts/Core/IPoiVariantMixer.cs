using System;
using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Core {
    public interface IPoiVariantMixer {
        // Up to count variants from the weighted pool under the mixing rules, in a random order; fewer when the rules
        // run out of variants.
        public List<PoiVariantDefinition> Mix(
            IReadOnlyList<ContractWeightedEntry<PoiVariantDefinition>> pool,
            PoiMixingRules rules,
            int count,
            Random random);
    }
}
