using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Core {
    // A variant comes up only for at least its minimum of live players and from its first flight of the run on.
    public sealed class PoiVariantAvailabilityRule : IPoiVariantAvailabilityRule {
        public bool IsAvailable(PoiVariantDefinition variant, PoiMixingConditions conditions) =>
            conditions.AlivePlayers >= variant.MinPlayers && conditions.LoopIndex >= variant.MinLoopIndex;
    }
}
