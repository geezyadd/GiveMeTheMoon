using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Core {
    public interface IContractDefinitionLookup {
        // The contract with this id in any tier of the catalog.
        public bool TryGetContract(string contractId, out ContractDefinition contract);
    }
}
