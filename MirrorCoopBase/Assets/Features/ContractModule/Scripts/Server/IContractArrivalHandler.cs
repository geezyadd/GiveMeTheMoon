namespace Features.ContractModule.Scripts.Server {
    // Server: what happens to the active contract when the ship lands at the next station. The seam where the
    // delivery stage settles the contract.
    public interface IContractArrivalHandler {
        public void ServerOnArrivedAtStation();
    }
}
