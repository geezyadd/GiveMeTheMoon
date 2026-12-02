using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Generated;

namespace Features.ContractModule.Scripts.Server {
    // Server: the points are mixed for the live players, and the crew may change at the station before takeoff, so a
    // contract taken for the next takeoff (Build, its flight is the run's, the parcel not taken) gets its points planned
    // again; the field copies its request only at launch. A contract whose parcel is being delivered from an earlier
    // flight and anything after takeoff are left as they are.
    public sealed class ContractPoiReplanner : IContractPoiReplanner {
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IContractStateService _contractStateService;

        public ContractPoiReplanner(IReadOnlyShipRunModel shipRunModel, IReadOnlyActiveContractModel activeContractModel,
                                    IContractStateService contractStateService) {
            _shipRunModel = shipRunModel;
            _activeContractModel = activeContractModel;
            _contractStateService = contractStateService;
        }

        public void ServerOnAlivePlayersChanged(int alivePlayers) {
            if (IsTakenForNextTakeoff() == false)
                return;

            _contractStateService.ServerPlanPoints(_activeContractModel.ContractId, _activeContractModel.Seed, _activeContractModel.RegularPoiCount,
                _activeContractModel.LoopIndex, alivePlayers);
        }

        private bool IsTakenForNextTakeoff() =>
            _shipRunModel.Phase == ShipRunPhase.Build
            && string.IsNullOrEmpty(_activeContractModel.ContractId) == false
            && _activeContractModel.LoopIndex == _shipRunModel.LoopIndex
            && _activeContractModel.ParcelState == ContractParcelState.NotTaken;
    }
}
