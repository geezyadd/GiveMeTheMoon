using UnityEngine;

namespace Features.BackpackFlightModule {
    // One burst: the acceleration of a physics step that gives the speed over the burst's time, never past the most
    // speed along it.
    public static class BackpackBurst {
        public static Vector3 Acceleration(Vector3 velocity, Vector3 direction, float speed, float mostSpeed,
            float burstSeconds, float deltaTime) {
            float wanted = speed * deltaTime / Mathf.Max(burstSeconds, deltaTime);
            float left = Mathf.Max(0f, mostSpeed - Vector3.Dot(velocity, direction));
            return direction * (Mathf.Min(wanted, left) / deltaTime);
        }
    }
}
