using UnityEngine;

namespace Features.PlaneModule {
    // The shot of the pilot climbing out of a plane without a wing: the camera glides from the far view to the side of the
    // cabin and stays there, fixed to the spinning plane. All in the plane's own frame, metres.
    public sealed class PlaneExitShot {
        private readonly Pose _from;
        private readonly Pose _to;
        private readonly float _glideSeconds;
        private float _seconds;

        public PlaneExitShot(PlaneDamageSettings settings, Pose from, Vector3 seat) {
            Vector3 eye = seat + settings.ExitShotEye;
            _from = from;
            _to = new Pose(eye, Quaternion.LookRotation(seat + settings.ExitShotTarget - eye, Vector3.up));
            _glideSeconds = settings.ExitShotSeconds;
        }

        public Pose Step(float deltaTime) {
            _seconds += deltaTime;
            float share = Mathf.SmoothStep(0f, 1f, _seconds / _glideSeconds);
            return new Pose(Vector3.Lerp(_from.position, _to.position, share), Quaternion.Slerp(_from.rotation, _to.rotation, share));
        }
    }
}
