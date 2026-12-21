using UnityEngine;

namespace Features.GrappleModule {
    // How hard a player pulls at a rope: the push of the move keys, m/s2. Full when it points away from the load,
    // nothing sideways or toward it, and it never brings the body over the top speed.
    public static class GrappleTowPush {
        // From here on (the cosine off the straight way back) the pull is full: 60 degrees.
        private const float FULL_ALONG = 0.5f;

        public static Vector3 Acceleration(Vector3 keys, Vector3 awayFromLoad, Vector3 velocity, float acceleration,
            float maxSpeed, float deltaTime) {
            Vector3 push = Vector3.ClampMagnitude(keys, 1f);
            if (push.sqrMagnitude < 0.0001f)
                return Vector3.zero;

            Vector3 direction = push.normalized;
            float share = Mathf.InverseLerp(0f, FULL_ALONG, Vector3.Dot(direction, awayFromLoad));
            float speedLeft = Mathf.Max(maxSpeed - Vector3.Dot(velocity, direction), 0f);
            return direction * Mathf.Min(acceleration * share * push.magnitude, speedLeft / deltaTime);
        }
    }
}
