using Features.ContractModule.Data;

namespace Features.ContractModule.Scripts.Server {
    // The server's writes of the contract state: the board's offers, the active contract and its points.
    public interface IContractStateService {
        public void ServerMakeOffers(int runSeed, int loopIndex);
        public void ServerClearBoard(int runSeed);
        public void ServerActivate(ContractOffer offer, int loopIndex);
        public void ServerClearActive();
        // Plans the active contract's points anew (all closed) for these live players and this flight of the run, and
        // asks the field for them.
        public void ServerPlanPoints(string contractId, int seed, int regularPoiCount, int loopIndex, int alivePlayers);
        // One point of the active contract changes (placed in the field, opened, done).
        public void ServerSetPoiState(int index, ContractPoiState state);
        public void ServerSetHintsFound(int hintsFound);
        public void ServerSetParcelState(ContractParcelState parcelState);
        // Tells every peer a contract message (a hint found, the parcel point open).
        public void ServerAnnounce(string message);
    }
}
