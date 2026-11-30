using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Server {
    public interface IContractFieldRequestWriter {
        // The next field makes room for these points of the contract, in this order (none: an empty list and no contract).
        public void Write(IReadOnlyList<ContractPoiState> points, ContractDefinition contract);
    }
}
