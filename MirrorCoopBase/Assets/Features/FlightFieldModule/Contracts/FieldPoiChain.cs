using System.Collections.Generic;
using UnityEngine;

namespace Features.FlightFieldModule.Contracts {
    // The points of interest as a chain: the first stands like any point, every next one a hop away from the one before
    // along one of the directions. No directions: no chain, every point stands on its own.
    public sealed class FieldPoiChain {
        public static readonly FieldPoiChain None = new(new List<FieldPoiDirection>(), Vector2.zero);

        public IReadOnlyList<FieldPoiDirection> Directions { get; }
        // The hop's length, meters (min, max).
        public Vector2 HopMeters { get; }
        public bool IsChain => Directions.Count > 0;

        public FieldPoiChain(IReadOnlyList<FieldPoiDirection> directions, Vector2 hopMeters) {
            Directions = directions;
            HopMeters = hopMeters;
        }
    }
}
