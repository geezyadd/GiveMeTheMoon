using System;
using UnityEngine;

namespace Features.ContractModule.Data {
    // One point of interest of the active contract as the crew sees it: its variant, where it stands, whether it is a
    // regular point or the parcel point, and how far the crew is with it.
    [Serializable]
    public struct ContractPoiState : IEquatable<ContractPoiState> {
        public string VariantId;
        public Vector3 Position;
        public ContractPoiRole Role;
        public ContractPoiStatus Status;

        public ContractPoiState(string variantId, Vector3 position, ContractPoiRole role, ContractPoiStatus status) {
            VariantId = variantId;
            Position = position;
            Role = role;
            Status = status;
        }

        public bool Equals(ContractPoiState other) =>
            VariantId == other.VariantId && Position == other.Position && Role == other.Role && Status == other.Status;

        public override bool Equals(object obj) =>
            obj is ContractPoiState other && Equals(other);

        public override int GetHashCode() =>
            HashCode.Combine(VariantId, Position, Role, Status);
    }
}
