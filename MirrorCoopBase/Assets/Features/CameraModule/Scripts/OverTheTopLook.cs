using UnityEngine;

namespace Features.CameraModule.Scripts {
    // A look that may go on over the top and under the bottom, all the way round. Upside down it turns the other way around
    // the up axis, so the view still goes where the mouse goes.
    public static class OverTheTopLook {
        private const float UPSIDE_DOWN_FROM = 90f;

        public static void Turn(float yawDelta, float pitchDelta, ref float yaw, ref float pitch) {
            bool isUpsideDown = Mathf.Abs(pitch) > UPSIDE_DOWN_FROM;
            yaw = Wrap(yaw + (isUpsideDown ? -yawDelta : yawDelta));
            pitch = Wrap(pitch + pitchDelta);
        }

        private static float Wrap(float degrees) =>
            Mathf.Repeat(degrees + 180f, 360f) - 180f;
    }
}
