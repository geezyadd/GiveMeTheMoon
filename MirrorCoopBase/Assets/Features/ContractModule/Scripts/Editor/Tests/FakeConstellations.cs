using System.Collections.Generic;
using Features.ContractModule.Scripts.Core;
using Features.FlightFieldModule.Contracts;
using UnityEngine;

namespace Features.ContractModule.Editor.Tests {
    // Two constellations at fixed directions, named "<id> stars", and a sky that records what it was told to show.
    public sealed class FakeConstellations : IContractConstellations, IContractSky {
        public const string EAST = "east";
        public const string NORTH = "north";

        public IReadOnlyList<FieldPoiDirection> Directions { get; } = new List<FieldPoiDirection> {
            new(EAST, Vector3.right),
            new(NORTH, Vector3.forward)
        };

        public List<string> Shown { get; } = new();
        public int HideCount { get; private set; }

        public bool TryGetDirection(string constellationId, out Vector3 direction) {
            direction = constellationId == EAST ? Vector3.right : constellationId == NORTH ? Vector3.forward : default;
            return constellationId == EAST || constellationId == NORTH;
        }

        public string GetDisplayName(string constellationId) =>
            constellationId + " stars";

        public void ServerShow(string constellationId) =>
            Shown.Add(constellationId);



        public void ServerHide() =>
            HideCount++;
    }
}
