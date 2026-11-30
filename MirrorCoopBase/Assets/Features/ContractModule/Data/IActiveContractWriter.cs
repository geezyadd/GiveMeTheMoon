using Features.ContractModule.Data.Generated;

namespace Features.ContractModule.Data {
    // The server's writes to the active contract's synced model.
    public interface IActiveContractWriter {
        public void ServerSetState(ActiveContractState value);
        public void ServerClearPoiStates();
        public void ServerAddPoiStates(ContractPoiState value);
        public void ServerSetPoiStates(int index, ContractPoiState value);
        public void ServerSetHintsFound(int value);
        public void ServerSetParcelState(ContractParcelState value);
        // A message every peer shows for a moment (not kept for later joiners).
        public void ServerAnnounce(string message);
    }
}
