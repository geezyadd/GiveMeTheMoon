using System.Collections.Generic;
using Features.FlightFieldModule.Contracts;
using UnityEngine;

namespace Features.ContractModule.Scripts.Core {
    // The constellations a chain of points may follow: their ids and world directions as painted (before the sky is
    // turned), and their names for the crew.
    public interface IContractConstellations {
        public IReadOnlyList<FieldPoiDirection> Directions { get; }
        public bool TryGetDirection(string constellationId, out Vector3 direction);
        public string GetDisplayName(string constellationId);
    }
}
