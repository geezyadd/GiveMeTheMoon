namespace Features.ContractModule.Scripts.Server {
    // Server: what happens to the active contract when the ship lands at the next station, and when it takes off again.
    public interface IContractArrivalHandler {
        public void ServerOnArrivedAtStation();
        // The ship leaves a station: a contract from an earlier flight that was not delivered there ends.
        public void ServerOnLeftStation(int loopIndex);
    }
}
