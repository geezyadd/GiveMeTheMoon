using UnityEngine;

namespace Features.FlightFieldModule.Contracts {
    // Where a published field put one requested point of interest: the index of its request, its middle on the flight
    // plane in the world now and, in a chain, the id of the direction it lies in from the point before (null for the
    // first point or without a chain).
    public readonly struct FieldPoiPlaced {
        public int RequestIndex { get; }
        public Vector3 Position { get; }
        public string DirectionId { get; }

        public FieldPoiPlaced(int requestIndex, Vector3 position, string directionId = null) {
            RequestIndex = requestIndex;
            Position = position;
            DirectionId = directionId;
        }
    }
}
