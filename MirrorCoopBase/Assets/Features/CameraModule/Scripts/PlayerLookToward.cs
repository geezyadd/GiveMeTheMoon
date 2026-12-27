using UnityEngine;

namespace Features.CameraModule.Scripts {
    // The yaw and pitch of a level look along a direction. Straight up or down the yaw stays as it was.
    public static class PlayerLookToward {
        private const float LEVEL_PART_MIN = 0.02f;

        public static void Find(Vector3 direction, ref float yaw, ref float pitch) {
            float level = new Vector2(direction.x, direction.z).magnitude;
            pitch = -Mathf.Atan2(direction.y, level) * Mathf.Rad2Deg;
            if (level > LEVEL_PART_MIN)
                yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        }
    }
}
