using System.Collections.Generic;
using Features.FlightFieldModule.Contracts;

namespace Features.ContractModule.Scripts.Core {
    // The constellations a chain of points may follow: their ids and world directions, and their names for the crew.
    public interface IContractConstellations {
        public IReadOnlyList<FieldPoiDirection> Directions { get; }
        public string GetDisplayName(string constellationId);
    }
}
