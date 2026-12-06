using UnityEngine;

namespace Features.CameraModule.Scripts.ViewMotion {
    // The view catches up with a sharp mouse turn a moment later instead of snapping to it; the lag has a limit.
    public sealed class LookInertia {
        private readonly FirstPersonViewMotionConfiguration _configuration;
        private float _yaw;
        private float _pitch;
        private float _yawSpeed;
        private float _pitchSpeed;
        private bool _hasLook;

        public LookInertia(FirstPersonViewMotionConfiguration configuration) =>
            _configuration = configuration;

        // yaw, pitch: where the mouse turned the look now, degrees.
        public CameraViewMotionPose Advance(float yaw, float pitch, float deltaTime) {
            if (_hasLook == false) {
                Reset(yaw, pitch);
                return CameraViewMotionPose.None;
            }

            float seconds = _configuration.LookLagSeconds;
            _yaw = Mathf.SmoothDampAngle(_yaw, yaw, ref _yawSpeed, seconds, Mathf.Infinity, deltaTime);
            _pitch = Mathf.SmoothDampAngle(_pitch, pitch, ref _pitchSpeed, seconds, Mathf.Infinity, deltaTime);

            float maxLag = _configuration.LookMaxLag;
            float yawLag = Mathf.Clamp(Mathf.DeltaAngle(yaw, _yaw), -maxLag, maxLag);
            float pitchLag = Mathf.Clamp(Mathf.DeltaAngle(pitch, _pitch), -maxLag, maxLag);
            // The lag never grows past its limit: the trailing look is kept at most that far behind.
            _yaw = yaw + yawLag;
            _pitch = pitch + pitchLag;
            return new CameraViewMotionPose(Vector3.zero, new Vector3(pitchLag, yawLag, 0f));
        }

        // The next look starts from where the mouse is, with no lag.
        public void Forget() =>
            _hasLook = false;

        private void Reset(float yaw, float pitch) {
            _yaw = yaw;
            _pitch = pitch;
            _yawSpeed = 0f;
            _pitchSpeed = 0f;
            _hasLook = true;
        }
    }
}
