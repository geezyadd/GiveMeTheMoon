using System;
using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Core {
    public interface IPoiSlotFiller {
        // What stands in which slot of a platform (its slots' tags, in order) under the variant's fill rules at this run.
        public List<PoiSlotFill> Fill(IReadOnlyList<PoiTag> slotTags, PoiVariantDefinition variant, int loopIndex, Random random);
    }
}
