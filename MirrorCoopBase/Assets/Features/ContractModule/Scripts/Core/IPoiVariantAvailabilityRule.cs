using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Core {
    public interface IPoiVariantAvailabilityRule {
        // Whether the variant may come up for these live players in this flight of the run.
        public bool IsAvailable(PoiVariantDefinition variant, PoiMixingConditions conditions);
    }
}
