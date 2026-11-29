using System;
using UnityEngine;

namespace Features.ContractModule.Data {
    // One point of interest of the active contract as the crew sees it: its variant, where it stands, whether it is a
    // regular point or the parcel point, how far the crew is with it and, in a chain, the constellation leading to it.
    [Serializable]
    public struct ContractPoiState : IEquatable<ContractPoiState> {
        public string VariantId;
        public Vector3 Position;
        public ContractPoiRole Role;
        public ContractPoiStatus Status;
        // In a constellation chain: the constellation this point lies toward from the point before (empty for the first).
        public string ConstellationId;

        public ContractPoiState(string variantId, Vector3 position, ContractPoiRole role, ContractPoiStatus status, string constellationId = null) {
            VariantId = variantId;
            Position = position;
            Role = role;
            Status = status;
            ConstellationId = constellationId;
        }

        public bool Equals(ContractPoiState other) =>
            VariantId == other.VariantId && Position == other.Position && Role == other.Role && Status == other.Status && ConstellationId == other.ConstellationId;

        public override bool Equals(object obj) =>
            obj is ContractPoiState other && Equals(other);

        public override int GetHashCode() =>
            HashCode.Combine(VariantId, Position, Role, Status, ConstellationId);
    }
}
