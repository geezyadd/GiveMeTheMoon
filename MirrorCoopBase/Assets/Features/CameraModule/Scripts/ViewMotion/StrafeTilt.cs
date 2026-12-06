using UnityEngine;

namespace Features.CameraModule.Scripts.ViewMotion {
    // Rolls the view toward a sideways step: walking left leans it left. The roll eases to its target.
    public sealed class StrafeTilt {
        private readonly FirstPersonViewMotionConfiguration _configuration;
        private float _roll;
        private float _rollSpeed;

        public StrafeTilt(FirstPersonViewMotionConfiguration configuration) =>
            _configuration = configuration;

        // sidewaysSpeed: the body's speed along the view's right axis, meters per second.
        public CameraViewMotionPose Advance(float sidewaysSpeed, float deltaTime) {
            float maxTilt = _configuration.StrafeMaxTilt;
            float target = Mathf.Clamp(-sidewaysSpeed / _configuration.WalkSpeed * maxTilt, -maxTilt, maxTilt);
            _roll = Mathf.SmoothDamp(_roll, target, ref _rollSpeed, _configuration.StrafeSmoothSeconds,
                Mathf.Infinity, deltaTime);
            return new CameraViewMotionPose(Vector3.zero, new Vector3(0f, 0f, _roll));
        }

        public void Reset() {
            _roll = 0f;
            _rollSpeed = 0f;
        }
    }
}
