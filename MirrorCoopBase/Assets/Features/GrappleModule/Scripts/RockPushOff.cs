using UnityEngine;

namespace Features.GrappleModule {
    // The velocity change that takes a body off a rock along its surface's normal. A body still coming in is stopped
    // first, or the push would only slow its fall onto the rock.
    public static class RockPushOff {
        public static Vector3 VelocityChange(Vector3 velocityAgainstRock, Vector3 normal, float speed) {
            float incoming = Mathf.Max(0f, -Vector3.Dot(velocityAgainstRock, normal));
            return normal * (speed + incoming);
        }
    }
}
