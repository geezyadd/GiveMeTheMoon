using System;

namespace Features.ContractModule.Data {
    // Server side: the writers of the contract board's and the active contract's synced models while their bridges
    // run on the server.
    public sealed class ContractWritersBindingModel {
        public IContractBoardWriter BoardWriter { get; private set; }
        public IActiveContractWriter ActiveContractWriter { get; private set; }
        public bool IsBound => BoardWriter != null && ActiveContractWriter != null;

        public event Action OnBindingChanged;

        public void BindBoard(IContractBoardWriter writer) {
            BoardWriter = writer;
            OnBindingChanged?.Invoke();
        }

        public void ClearBoard(IContractBoardWriter writer) {
            if (BoardWriter != writer)
                return;

            BoardWriter = null;
            OnBindingChanged?.Invoke();
        }

        public void BindActiveContract(IActiveContractWriter writer) {
            ActiveContractWriter = writer;
            OnBindingChanged?.Invoke();
        }

        public void ClearActiveContract(IActiveContractWriter writer) {
            if (ActiveContractWriter != writer)
                return;

            ActiveContractWriter = null;
            OnBindingChanged?.Invoke();
        }
    }
}
