using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Core {
    public interface IContractPoiPlanner {
        // The points of a contract taken with this seed: the regular ones (their variants mixed from the pool among those
        // available for the conditions), then the parcel point; all closed and not placed yet.
        public List<ContractPoiState> Plan(ContractDefinition contract, int seed, int regularCount, PoiMixingConditions conditions);
    }
}
