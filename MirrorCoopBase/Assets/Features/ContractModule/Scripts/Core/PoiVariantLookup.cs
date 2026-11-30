using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Core {
    // The POI variants of the whole catalog, collected once on first use: the catalog does not change in a session.
    public sealed class PoiVariantLookup : IPoiVariantLookup {
        private readonly ContractTierCatalog _contractTierCatalog;
        private readonly List<PoiVariantDefinition> _variants = new();
        private readonly Dictionary<string, PoiVariantDefinition> _byId = new();
        private bool _isCollected;

        public IReadOnlyList<PoiVariantDefinition> AllVariants {
            get {
                Collect();
                return _variants;
            }
        }

        public PoiVariantLookup(ContractTierCatalog contractTierCatalog) =>
            _contractTierCatalog = contractTierCatalog;

        public bool TryGetVariant(string variantId, out PoiVariantDefinition variant) {
            Collect();
            variant = null;
            return string.IsNullOrEmpty(variantId) == false && _byId.TryGetValue(variantId, out variant);
        }

        private void Collect() {
            if (_isCollected)
                return;

            _isCollected = true;
            foreach (ContractTierDefinition tier in _contractTierCatalog.Tiers) {
                foreach (ContractWeightedEntry<ContractDefinition> entry in tier.Contracts)
                    CollectContract(entry.Item);
            }
        }

        private void CollectContract(ContractDefinition contract) {
            if (contract == null)
                return;

            foreach (ContractWeightedEntry<PoiVariantDefinition> entry in contract.PoiVariants)
                Add(entry.Item);

            Add(contract.ObservatoryVariant);
            Add(contract.ParcelPointVariant);
        }

        private void Add(PoiVariantDefinition variant) {
            if (variant == null || string.IsNullOrEmpty(variant.Id) || _byId.ContainsKey(variant.Id))
                return;

            _byId.Add(variant.Id, variant);
            _variants.Add(variant);
        }
    }
}
