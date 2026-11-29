using Features.ContractModule.Data.Generated;

namespace Features.ContractModule.Data {
    // The server's writes to the active contract's synced model.
    public interface IActiveContractWriter {
        public void ServerSetState(ActiveContractState value);
        public void ServerClearPoiStates();
    }
}
