using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Core {
    public sealed class ContractTierSelector : IContractTierSelector {
        private readonly ContractTierCatalog _contractTierCatalog;

        public ContractTierSelector(ContractTierCatalog contractTierCatalog) =>
            _contractTierCatalog = contractTierCatalog;

        public bool TrySelectTier(int loopIndex, out ContractTierDefinition tier) {
            tier = null;
            for (int i = 0; i < _contractTierCatalog.Tiers.Count; i++) {
                ContractTierDefinition candidate = _contractTierCatalog.Tiers[i];
                if (IsBetterTier(candidate, tier, loopIndex))
                    tier = candidate;
            }

            return tier != null;
        }

        private static bool IsBetterTier(ContractTierDefinition candidate, ContractTierDefinition best, int loopIndex) =>
            candidate.MinLoopIndex <= loopIndex && (best == null || candidate.MinLoopIndex > best.MinLoopIndex);
    }
}
