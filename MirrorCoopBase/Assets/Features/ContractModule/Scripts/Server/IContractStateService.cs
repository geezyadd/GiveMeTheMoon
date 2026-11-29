using Features.ContractModule.Data;

namespace Features.ContractModule.Scripts.Server {
    // The server's writes of the contract state: the board's offers and the active contract.
    public interface IContractStateService {
        public void ServerMakeOffers(int runSeed, int loopIndex);
        public void ServerClearBoard(int runSeed);
        public void ServerActivate(ContractOffer offer, int loopIndex);
        public void ServerClearActive();
    }
}
