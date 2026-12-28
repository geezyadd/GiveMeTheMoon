using Features.FloatingControllerModule;
using UnityEngine;

namespace Features.CharacterMovableModule.Scripts.Landing {
    // Looks along the body's flight for the floor it will stand on: still ground under the path within the body's standing
    // height. A loose object (anything with a rigidbody, a rock) and a moving carrier are no such floor.
    public sealed class FloorLandingTrace {
        private const int Samples = 16;
        // A dense search has a sample at least this often, metres: a fast body's path is long, and between the usual ones it could miss the floor.
        private const float DenseSpacing = 1.5f;
        // The rays start a little above the path, so a body already low over the floor still finds it.
        private const float RayLift = 0.5f;
        // A platform's rim is lower than its floor in places. From this far before the touchdown to this far behind it, metres,
        // a floor up to this much higher is the one to come down on: at the rim's height the body would hit the step.
        private const float StepBefore = 2f;
        private const float StepBehind = 8f;
        private const float StepHeight = 3f;
        private const float StepSpacing = 0.5f;

        // The distance along the path to the touchdown and the floor's height there. A floor over the body is no landing: it
        // would have to go through it.
        public bool TryFindTouchdown(Vector3 position, Vector3 velocity, FloorLandingConfiguration configuration,
            out float distance, out float floorHeight, bool isDense = false) {
            float reach = velocity.magnitude * configuration.ApproachSeconds;
            int samples = isDense ? Mathf.Max(Samples, Mathf.CeilToInt(reach / DenseSpacing)) : Samples;
            Vector3 direction = velocity.normalized;
            for (int i = 0; i <= samples; i++) {
                distance = reach * i / samples;
                if (IsOverFloor(position + direction * distance, configuration, out floorHeight)
                    && position.y >= floorHeight)
                    return true;
            }

            distance = 0f;
            floorHeight = 0f;
            return false;
        }

        // The highest floor around a touchdown, along the way the body flies.
        public float HighestFloorAt(Vector3 touchdown, Vector3 way, float floorHeight, FloorLandingConfiguration configuration) =>
            HighestFloorAlong(touchdown - way * StepBefore, way, StepBefore + StepBehind, floorHeight, configuration);

        // The highest floor from a point this far along the way, no more than a step higher than the given floor.
        public float HighestFloorAlong(Vector3 point, Vector3 way, float length, float floorHeight,
            FloorLandingConfiguration configuration) {
            float highest = floorHeight;
            for (float along = 0f; along <= length; along += StepSpacing) {
                Vector3 above = point + way * along;
                above.y = floorHeight + StepHeight;
                if (Physics.Raycast(above, Vector3.down, out RaycastHit hit, StepHeight, configuration.FloorMask,
                        QueryTriggerInteraction.Ignore) && IsFloor(hit, configuration))
                    highest = Mathf.Max(highest, hit.point.y);
            }

            return highest;
        }

        public bool IsOverFloor(Vector3 point, FloorLandingConfiguration configuration, out float floorHeight) {
            float length = RayLift + configuration.StandHeight + configuration.StandHeightMargin;
            bool isHit = Physics.Raycast(point + Vector3.up * RayLift, Vector3.down, out RaycastHit hit, length,
                configuration.FloorMask, QueryTriggerInteraction.Ignore);
            floorHeight = hit.point.y;
            return isHit && IsFloor(hit, configuration);
        }

        private static bool IsFloor(RaycastHit hit, FloorLandingConfiguration configuration) =>
            hit.rigidbody == null
            && Vector3.Angle(hit.normal, Vector3.up) <= configuration.MaxSlopeDegrees
            && hit.collider.GetComponentInParent<ICarrier>() == null;
    }
}
