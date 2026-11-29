using UnityEngine;

namespace Features.FlightFieldModule.Scripts.Model {
    // One placed point of interest of a generated field: the index of its request, its middle in field space (the
    // field root's local space: x along Right, y up from the flight plane, z along Forward) and, in a chain, the id of
    // the direction it lies in from the point before (null for the first point or without a chain).
    public readonly struct FieldPoiPlacement {
        public int RequestIndex { get; }
        public Vector3 FieldPosition { get; }
        public string DirectionId { get; }

        public FieldPoiPlacement(int requestIndex, Vector3 fieldPosition, string directionId = null) {
            RequestIndex = requestIndex;
            FieldPosition = fieldPosition;
            DirectionId = directionId;
        }
    }
}
