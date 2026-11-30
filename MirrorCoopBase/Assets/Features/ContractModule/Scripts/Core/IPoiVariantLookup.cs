using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Core {
    public interface IPoiVariantLookup {
        // Every POI variant any contract of the catalog may use (its pools and its parcel point), each once.
        public IReadOnlyList<PoiVariantDefinition> AllVariants { get; }
        public bool TryGetVariant(string variantId, out PoiVariantDefinition variant);
    }
}
