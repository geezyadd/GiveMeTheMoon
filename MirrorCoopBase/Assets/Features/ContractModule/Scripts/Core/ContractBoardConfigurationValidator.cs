using System;
using Features.ContractModule.Scripts.Configurations;
using Zenject;

namespace Features.ContractModule.Scripts.Core {
    // The one startup check of the board's distances.
    public sealed class ContractBoardConfigurationValidator : IInitializable {
        private readonly ContractBoardConfiguration _contractBoardConfiguration;
        private readonly IContractBoardAccessRule _contractBoardAccessRule;

        public ContractBoardConfigurationValidator(
            ContractBoardConfiguration contractBoardConfiguration,
            IContractBoardAccessRule contractBoardAccessRule) {
            _contractBoardConfiguration = contractBoardConfiguration;
            _contractBoardAccessRule = contractBoardAccessRule;
        }

        public void Initialize() {
            bool isValid = _contractBoardAccessRule.IsDistanceOrderValid(
                _contractBoardConfiguration.OpenDistance,
                _contractBoardConfiguration.KeepOpenDistance,
                _contractBoardConfiguration.RequestDistance);
            if (isValid == false)
                throw new InvalidOperationException($"{_contractBoardConfiguration.name}: the open distance must be below the keep-open distance, which must not exceed the request distance.");
        }
    }
}
