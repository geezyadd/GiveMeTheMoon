using UnityEngine;

namespace Features.TentacleModule.Scripts.Core {
    // A grabber's throw: the velocity of a lob from where the player is let go onto the throw point, topping out
    // apexMeters above the higher of the two (gravity: its downward strength, m/s²).
    public static class TentacleThrowRule {
        public static Vector3 LobVelocity(Vector3 start, Vector3 target, float apexMeters, float gravity) {
            gravity = Mathf.Max(0.1f, gravity);
            float apex = Mathf.Max(start.y, target.y) + Mathf.Max(0f, apexMeters);
            float up = Mathf.Sqrt(2f * gravity * (apex - start.y));
            float seconds = FlightSeconds(start, target, apexMeters, gravity);
            Vector3 across = target - start;
            across.y = 0f;
            return across / seconds + Vector3.up * up;
        }

        public static float FlightSeconds(Vector3 start, Vector3 target, float apexMeters, float gravity) {
            gravity = Mathf.Max(0.1f, gravity);
            float apex = Mathf.Max(start.y, target.y) + Mathf.Max(0f, apexMeters);
            return Mathf.Sqrt(2f * (apex - start.y) / gravity) + Mathf.Sqrt(2f * (apex - target.y) / gravity);
        }
    }
}
