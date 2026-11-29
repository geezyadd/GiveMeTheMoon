namespace Features.ContractModule.Scripts.Server {
    // No parcel can be delivered yet, so a contract still active at the next station ends without money.
    public sealed class ContractArrivalHandler : IContractArrivalHandler {
        private readonly IContractStateService _contractStateService;

        public ContractArrivalHandler(IContractStateService contractStateService) =>
            _contractStateService = contractStateService;

        public void ServerOnArrivedAtStation() =>
            _contractStateService.ServerClearActive();
    }
}
