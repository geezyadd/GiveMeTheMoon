using System;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using Features.DirectorModule.Data;
using Zenject;

namespace Features.ContractModule.Scripts.Systems {
    // Gives the director the active contract's tension floor and ceiling; with no contract the limits are open.
    public sealed class ContractTensionLimitsSystem : IInitializable, IDisposable {
        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IContractDefinitionLookup _contractDefinitionLookup;
        private readonly TensionModel _tensionModel;

        public ContractTensionLimitsSystem(IReadOnlyActiveContractModel activeContractModel,
                                           IContractDefinitionLookup contractDefinitionLookup, TensionModel tensionModel) {
            _activeContractModel = activeContractModel;
            _contractDefinitionLookup = contractDefinitionLookup;
            _tensionModel = tensionModel;
        }

        public void Initialize() {
            _activeContractModel.OnContractIdChanged += Apply;
            _activeContractModel.OnAvailableChanged += Apply;
            Apply();
        }

        public void Dispose() {
            _activeContractModel.OnContractIdChanged -= Apply;
            _activeContractModel.OnAvailableChanged -= Apply;
        }

        private void Apply() {
            if (_activeContractModel.IsAvailable
                && string.IsNullOrEmpty(_activeContractModel.ContractId) == false
                && _contractDefinitionLookup.TryGetContract(_activeContractModel.ContractId, out ContractDefinition contract))
                _tensionModel.SetLimits(contract.TensionFloor, contract.TensionCeiling);
            else
                _tensionModel.ResetLimits();
        }
    }
}
