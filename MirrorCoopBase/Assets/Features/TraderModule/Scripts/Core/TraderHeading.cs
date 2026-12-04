using UnityEngine;

namespace Features.TraderModule.Scripts.Core {
    // The ship's heading on the ground plane; a ship pointing straight up or down counts as heading along world forward.
    public static class TraderHeading {
        private const float MIN_SQR_LENGTH = 0.0001f;

        public static Vector3 Flatten(Vector3 forward) {
            forward.y = 0f;
            return forward.sqrMagnitude < MIN_SQR_LENGTH ? Vector3.forward : forward.normalized;
        }
    }
}
