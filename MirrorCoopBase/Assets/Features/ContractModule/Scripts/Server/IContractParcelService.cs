using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Network;
using UnityEngine;

namespace Features.ContractModule.Scripts.Server {
    // Server: the active contract's parcel crate, from the parcel point to a receiver.
    public interface IContractParcelService {
        public void ServerSpawn(ParcelDefinition parcel, Pose pose);
        public void ServerOnParcelTaken(ContractParcel parcel);
        // True when the parcel was delivered there (the contract paid and settled).
        public bool ServerTryDeliver(ContractParcel parcel, ContractParcelReceiver receiver);
        public void ServerOnParcelLost(ContractParcel parcel);
    }
}
