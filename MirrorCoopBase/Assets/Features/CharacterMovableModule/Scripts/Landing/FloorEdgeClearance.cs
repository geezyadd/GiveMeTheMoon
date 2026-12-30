using UnityEngine;

namespace Features.CharacterMovableModule.Scripts.Landing {
    // Brings a somersault over a platform's edge: a body coming in lower than the floor just ahead is lifted onto it, and one
    // whose somersault ends short of the edge is held up until it is over the floor. Away from an edge it changes nothing.
    public sealed class FloorEdgeClearance {
        private readonly FloorLandingTrace _trace;

        private float _firstFloor;
        private float _heldSeconds;

        public FloorEdgeClearance(FloorLandingTrace trace) =>
            _trace = trace;

        // floorHeight: the floor the somersault is to end on.
        public void Begin(float floorHeight) {
            _firstFloor = floorHeight;
            _heldSeconds = 0f;
        }

        // The highest floor the body reaches in the next moment.
        public float FloorAhead(Vector3 position, Vector3 velocity, FloorLandingConfiguration configuration) {
            var planar = new Vector3(velocity.x, 0f, velocity.z);
            return _trace.HighestFloorAlong(position, planar.normalized, planar.magnitude * configuration.EdgeLookSeconds,
                _firstFloor, configuration);
        }

        // The somersault is over, but the floor is only ahead: it goes on for a moment.
        public bool Holds(Vector3 position, Vector3 velocity, FloorLandingConfiguration configuration, float deltaTime) {
            if (_heldSeconds >= configuration.EdgeHoldSeconds || _trace.IsOverFloor(position, configuration, out _))
                return false;

            _heldSeconds += deltaTime;
            Vector3 ahead = new Vector3(velocity.x, 0f, velocity.z) * configuration.EdgeLookSeconds;
            return _trace.IsOverFloor(position + ahead, configuration, out _)
                   || _trace.IsOverFloor(position + ahead * 0.5f, configuration, out _);
        }
    }
}
