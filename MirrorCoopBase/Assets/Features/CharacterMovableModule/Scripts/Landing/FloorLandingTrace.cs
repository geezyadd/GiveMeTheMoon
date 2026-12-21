using Features.FloatingControllerModule;
using UnityEngine;

namespace Features.CharacterMovableModule.Scripts.Landing {
    // Looks along the body's flight for the floor it will stand on: still ground under the path within the body's standing
    // height. A loose object (anything with a rigidbody, a rock) and a moving carrier are no such floor.
    public sealed class FloorLandingTrace {
        private const int Samples = 16;
        // The rays start a little above the path, so a body already low over the floor still finds it.
        private const float RayLift = 0.5f;

        // The distance along the path to the touchdown and the floor's height there. A floor over the body is no landing: it
        // would have to go through it.
        public bool TryFindTouchdown(Vector3 position, Vector3 velocity, FloorLandingConfiguration configuration,
            out float distance, out float floorHeight) {
            float reach = velocity.magnitude * configuration.ApproachSeconds;
            Vector3 direction = velocity.normalized;
            for (int i = 0; i <= Samples; i++) {
                distance = reach * i / Samples;
                if (IsOverFloor(position + direction * distance, configuration, out floorHeight)
                    && position.y >= floorHeight)
                    return true;
            }

            distance = 0f;
            floorHeight = 0f;
            return false;
        }

        public bool IsOverFloor(Vector3 point, FloorLandingConfiguration configuration, out float floorHeight) {
            float length = RayLift + configuration.StandHeight + configuration.StandHeightMargin;
            bool isHit = Physics.Raycast(point + Vector3.up * RayLift, Vector3.down, out RaycastHit hit, length,
                configuration.FloorMask, QueryTriggerInteraction.Ignore);
            floorHeight = hit.point.y;
            return isHit
                   && hit.rigidbody == null
                   && Vector3.Angle(hit.normal, Vector3.up) <= configuration.MaxSlopeDegrees
                   && hit.collider.GetComponentInParent<ICarrier>() == null;
        }
    }
}
