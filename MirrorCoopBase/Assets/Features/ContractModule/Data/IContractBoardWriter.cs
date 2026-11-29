using Features.ContractModule.Data.Generated;

namespace Features.ContractModule.Data {
    // The server's writes to the contract board's synced model.
    public interface IContractBoardWriter {
        public void ServerSetState(ContractBoardState value);
        public void ServerAddOffers(ContractOffer value);
        public void ServerClearOffers();
    }
}
