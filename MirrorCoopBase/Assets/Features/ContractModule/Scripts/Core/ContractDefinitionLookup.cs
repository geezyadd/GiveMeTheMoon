using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Core {
    // A few tiers with a few contracts each: a scan is cheap and keeps no cache.
    public sealed class ContractDefinitionLookup : IContractDefinitionLookup {
        private readonly ContractTierCatalog _contractTierCatalog;

        public ContractDefinitionLookup(ContractTierCatalog contractTierCatalog) =>
            _contractTierCatalog = contractTierCatalog;

        public bool TryGetContract(string contractId, out ContractDefinition contract) {
            contract = null;
            if (string.IsNullOrEmpty(contractId))
                return false;

            for (int tierIndex = 0; tierIndex < _contractTierCatalog.Tiers.Count; tierIndex++) {
                if (TryFindInTier(_contractTierCatalog.Tiers[tierIndex], contractId, out contract))
                    return true;
            }

            return false;
        }

        private static bool TryFindInTier(ContractTierDefinition tier, string contractId, out ContractDefinition contract) {
            contract = null;
            for (int i = 0; i < tier.Contracts.Count; i++) {
                ContractDefinition candidate = tier.Contracts[i].Item;
                if (candidate.Id != contractId)
                    continue;

                contract = candidate;
                return true;
            }

            return false;
        }
    }
}
