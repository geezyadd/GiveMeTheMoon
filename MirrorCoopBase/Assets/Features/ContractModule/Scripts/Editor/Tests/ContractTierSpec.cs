using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Editor.Tests {
    // One tier as a test writes it into a catalog.
    public readonly struct ContractTierSpec {
        public int MinLoopIndex { get; }
        public int MinOffers { get; }
        public int MaxOffers { get; }
        public float RewardMultiplier { get; }
        public ContractDefinition[] Contracts { get; }

        public ContractTierSpec(int minLoopIndex, int minOffers, int maxOffers, float rewardMultiplier, params ContractDefinition[] contracts) {
            MinLoopIndex = minLoopIndex;
            MinOffers = minOffers;
            MaxOffers = maxOffers;
            RewardMultiplier = rewardMultiplier;
            Contracts = contracts;
        }
    }
}
