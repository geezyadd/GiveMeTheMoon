using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using Features.FlightFieldModule.Contracts;

namespace Features.ContractModule.Scripts.Server {
    // Server: when the field with the contract's points is published, every point gets its place (and in a chain the
    // constellation leading to it); a chain opens only its first point (on the sonar), the hints open the rest one by
    // one; without a chain every regular point opens at once. The parcel point waits for the regular ones. When the field
    // is taken down at the end of the flight, everything spawned for the points goes with it and the sky is cleared.
    public sealed class ContractPoiFieldListener : IFieldPoiListener {
        private const int FIRST_POINT = 0;

        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IContractStateService _contractStateService;
        private readonly IContractPoiPlatforms _contractPoiPlatforms;
        private readonly IContractPoiOpener _contractPoiOpener;
        private readonly IContractDefinitionLookup _contractDefinitionLookup;
        private readonly IContractSky _contractSky;

        public ContractPoiFieldListener(IReadOnlyActiveContractModel activeContractModel, IContractStateService contractStateService,
                                        IContractPoiPlatforms contractPoiPlatforms, IContractPoiOpener contractPoiOpener,
                                        IContractDefinitionLookup contractDefinitionLookup, IContractSky contractSky) {
            _activeContractModel = activeContractModel;
            _contractStateService = contractStateService;
            _contractPoiPlatforms = contractPoiPlatforms;
            _contractPoiOpener = contractPoiOpener;
            _contractDefinitionLookup = contractDefinitionLookup;
            _contractSky = contractSky;
        }

        public void ServerOnPointsPlaced(IReadOnlyList<FieldPoiPlaced> points) {
            _contractPoiPlatforms.ServerDespawnAll();
            _contractPoiOpener.ServerReset();
            bool isChain = _contractDefinitionLookup.TryGetContract(_activeContractModel.ContractId, out ContractDefinition contract) && contract.IsConstellationChain;
            IReadOnlyList<ContractPoiState> states = _activeContractModel.PoiStates;
            foreach (FieldPoiPlaced point in points) {
                if (point.RequestIndex < 0 || point.RequestIndex >= states.Count)
                    continue;

                ContractPoiState state = states[point.RequestIndex];
                state.Position = point.Position;
                state.ConstellationId = point.DirectionId;
                _contractStateService.ServerSetPoiState(point.RequestIndex, state);
                bool opens = isChain ? point.RequestIndex == FIRST_POINT : state.Role == ContractPoiRole.Regular;
                if (opens)
                    _contractPoiOpener.ServerOpen(point.RequestIndex, ContractPoiStatus.Open);
            }
        }

        public void ServerOnFieldCleared() {
            _contractPoiPlatforms.ServerDespawnAll();
            _contractPoiOpener.ServerReset();
            _contractSky.ServerHide();
        }
    }
}
