using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Network;
using Features.ContractModule.Scripts.Server;
using UnityEngine;

namespace Features.ContractModule.Editor.Tests {
    // Records where the server would lay a parcel out instead of spawning a Mirror object.
    public sealed class RecordingParcelService : IContractParcelService {
        public List<Pose> Spawned { get; } = new();

        public void ServerSpawn(ParcelDefinition parcel, Pose pose) =>
            Spawned.Add(pose);

        public void ServerOnParcelTaken(ContractParcel parcel) { }

        public bool ServerTryDeliver(ContractParcel parcel, ContractParcelReceiver receiver) =>
            false;

        public void ServerOnParcelLost(ContractParcel parcel) { }
    }
}
