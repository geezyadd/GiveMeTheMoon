using UnityEngine;

namespace Features.FlightFieldModule.Contracts {
    // A direction a chain of points of interest may follow from one point to the next (a constellation on the sky):
    // its id and its world direction (only its part on the ground plane counts).
    public readonly struct FieldPoiDirection {
        public string Id { get; }
        public Vector3 WorldDirection { get; }

        public FieldPoiDirection(string id, Vector3 worldDirection) {
            Id = id;
            WorldDirection = worldDirection;
        }
    }
}
