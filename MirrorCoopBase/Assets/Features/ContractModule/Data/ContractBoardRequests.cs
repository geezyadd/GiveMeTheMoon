using System;

namespace Features.ContractModule.Data {
    // What the local player asks for at the contract board window: take an offer or decline the active contract.
    public sealed class ContractBoardRequests {
        public event Action<int> OnTakeRequested;
        public event Action OnDeclineRequested;

        public void RequestTake(int offerIndex) =>
            OnTakeRequested?.Invoke(offerIndex);

        public void RequestDecline() =>
            OnDeclineRequested?.Invoke();
    }
}
