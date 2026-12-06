using Features.ContractModule.Scripts.Network;

namespace Features.ContractModule.Scripts.Server {
    // Server: the active contract's parcel crate while it exists (for creatures that go for it).
    public interface IContractParcelSource {
        public bool TryGetParcel(out ContractParcel parcel);
    }
}
