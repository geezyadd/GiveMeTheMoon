using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;

namespace Features.ContractModule.Scripts.Server {
    // A contract whose parcel came along (on board) waits at the next station until the parcel is put on the receiver
    // or the ship takes off again; any other contract ends on landing without money. Taking off with an earlier flight's
    // contract still open ends it: its parcel was not delivered.
    public sealed class ContractArrivalHandler : IContractArrivalHandler {
        private const string DELIVER_MESSAGE = "Put the parcel on the station's receiver to finish the contract.";
        private const string NOT_DELIVERED_MESSAGE = "The parcel was not delivered: the contract is over.";

        private readonly IContractStateService _contractStateService;
        private readonly IReadOnlyActiveContractModel _activeContractModel;

        public ContractArrivalHandler(IContractStateService contractStateService, IReadOnlyActiveContractModel activeContractModel) {
            _contractStateService = contractStateService;
            _activeContractModel = activeContractModel;
        }

        public void ServerOnArrivedAtStation() {
            if (HasContract() && _activeContractModel.ParcelState == ContractParcelState.OnBoard) {
                _contractStateService.ServerAnnounce(DELIVER_MESSAGE);
                return;
            }

            _contractStateService.ServerClearActive();
        }

        public void ServerOnLeftStation(int loopIndex) {
            if (HasContract() == false || _activeContractModel.LoopIndex >= loopIndex)
                return;

            _contractStateService.ServerAnnounce(NOT_DELIVERED_MESSAGE);
            _contractStateService.ServerClearActive();
        }

        private bool HasContract() =>
            string.IsNullOrEmpty(_activeContractModel.ContractId) == false;
    }
}
