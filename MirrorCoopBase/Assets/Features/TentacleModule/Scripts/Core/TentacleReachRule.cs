using UnityEngine;

namespace Features.TentacleModule.Scripts.Core {
    // How far a held ship may turn: the grip it turns with must stay within the tentacle's taut length of its root, or
    // at least not move further from it (a ship already pulled out that far may still turn back).
    public static class TentacleReachRule {
        public static bool AllowsTurn(Vector3 root, Vector3 position, Vector3 gripFromPosition, Quaternion from, Quaternion to, float tautMeters) {
            float next = Vector3.Distance(root, position + to * gripFromPosition);
            if (next <= tautMeters)
                return true;

            float now = Vector3.Distance(root, position + from * gripFromPosition);
            return next <= now;
        }

        // Whether it can hold a ship flying at velocity when it starts braking now at brakeAcceleration: where the grip
        // comes to a stop must be within the tentacle's taut length of its root. Otherwise it reaches out and misses.
        public static bool CanHold(Vector3 root, Vector3 grip, Vector3 velocity, float brakeAcceleration, float tautMeters) {
            Vector3 stopGrip = brakeAcceleration > 0f ? grip + velocity * (velocity.magnitude / (2f * brakeAcceleration)) : grip;
            return Vector3.Distance(root, stopGrip) <= tautMeters;
        }
    }
}
