using UnityEngine;

namespace Features.TraderModule.Scripts.Core {
    // Where the trader's island stands: straight ahead of the ship along its heading on the ground plane, at the given
    // height from the ship's flight plane, turned by the given yaw.
    public sealed class TraderPlacementRule {
        public Pose PlaceAhead(Vector3 shipPosition, Vector3 shipForward, float distance, float heightOffset, float yawDegrees) {
            Vector3 heading = TraderHeading.Flatten(shipForward);
            Vector3 position = shipPosition + heading * distance + Vector3.up * heightOffset;
            return new Pose(position, Quaternion.Euler(0f, yawDegrees, 0f));
        }
    }
}
