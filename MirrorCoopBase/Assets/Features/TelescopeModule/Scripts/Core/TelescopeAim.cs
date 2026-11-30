using UnityEngine;

namespace Features.TelescopeModule.Core {
    // Where a telescope looks, in its mount's frame: yaw all the way round, pitch (positive up) within its limits.
    public sealed class TelescopeAim {
        private const float HALF_TURN_DEGREES = 180f;
        private const float FULL_TURN_DEGREES = 360f;

        private readonly float _minPitch;
        private readonly float _maxPitch;

        public float Yaw { get; private set; }
        public float Pitch { get; private set; }

        public TelescopeAim(float minPitch, float maxPitch) {
            _minPitch = minPitch;
            _maxPitch = maxPitch;
        }

        public void Set(float yaw, float pitch) {
            Yaw = Mathf.Repeat(yaw + HALF_TURN_DEGREES, FULL_TURN_DEGREES) - HALF_TURN_DEGREES;
            Pitch = Mathf.Clamp(pitch, _minPitch, _maxPitch);
        }

        public void Turn(Vector2 degrees) =>
            Set(Yaw + degrees.x, Pitch + degrees.y);

        // Yaw (x) and pitch (y) of a direction in the mount's frame.
        public static Vector2 FromDirection(Vector3 direction) =>
            new(Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg,
                Mathf.Atan2(direction.y, new Vector2(direction.x, direction.z).magnitude) * Mathf.Rad2Deg);
    }
}
