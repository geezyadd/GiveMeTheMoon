using UnityEngine;

namespace Features.FlybyModule.Scripts.Core {
    // Builds a pass on the ground plane along the given course (world yaw, any direction): from the half length before
    // the crossing to as far after it, crossing straight above (positive height) or below (negative) the ship, so at
    // the middle of the pass the two share X and Z.
    public sealed class FlybyPathRule {
        public FlybyPath Build(float courseYawDegrees, float halfLength, float relativeSpeed, float crossingHeight) {
            Vector3 course = Quaternion.Euler(0f, courseYawDegrees, 0f) * Vector3.forward;
            Vector3 startOffset = -course * halfLength + Vector3.up * crossingHeight;
            return new FlybyPath(startOffset, course * relativeSpeed, 2f * halfLength / relativeSpeed);
        }
    }
}
