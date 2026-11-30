using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using Features.ShipModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.ContractModule.Scripts.Server {
    // Server, every tick: a point the crew knows only by its constellation (Hinted) is found once the ship comes within
    // the contract's discovery radius on the ground plane: it opens and shows on everyone's sonar.
    public sealed class ContractPoiDiscoverySystem : ITickable {
        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IContractStateService _contractStateService;
        private readonly IContractDefinitionLookup _contractDefinitionLookup;
        private readonly IShipRunBindingModel _shipRunBindingModel;

        public ContractPoiDiscoverySystem(IReadOnlyActiveContractModel activeContractModel, IContractStateService contractStateService,
                                          IContractDefinitionLookup contractDefinitionLookup, IShipRunBindingModel shipRunBindingModel) {
            _activeContractModel = activeContractModel;
            _contractStateService = contractStateService;
            _contractDefinitionLookup = contractDefinitionLookup;
            _shipRunBindingModel = shipRunBindingModel;
        }

        public void Tick() {
            ShipBase ship = _shipRunBindingModel.Ship;
            if (NetworkServer.active == false || ship == null || _activeContractModel.IsAvailable == false)
                return;

            IReadOnlyList<ContractPoiState> states = _activeContractModel.PoiStates;
            for (int i = 0; i < states.Count; i++) {
                if (states[i].Status == ContractPoiStatus.Hinted && IsNear(ship.transform.position, states[i].Position))
                    Discover(i, states[i]);
            }
        }

        private bool IsNear(Vector3 shipPosition, Vector3 point) {
            if (_contractDefinitionLookup.TryGetContract(_activeContractModel.ContractId, out ContractDefinition contract) == false)
                return false;

            Vector2 offset = new(shipPosition.x - point.x, shipPosition.z - point.z);
            return offset.sqrMagnitude <= contract.DiscoveryRadius * contract.DiscoveryRadius;
        }

        private void Discover(int index, ContractPoiState state) {
            state.Status = ContractPoiStatus.Open;
            _contractStateService.ServerSetPoiState(index, state);
        }
    }
}
