using UnityEngine;

namespace Features.CameraModule.Scripts.ViewMotion {
    // The view's rise and sink on every step and its sway from foot to foot (half as often): a figure eight. The step
    // phase moves with the distance walked, not with time, so the steps match the speed; the bob grows and settles
    // smoothly when the walk begins and stops. Running steps are longer and the bob larger.
    public sealed class HeadBob {
        private readonly FirstPersonViewMotionConfiguration _configuration;
        private float _phase;
        private float _weight;
        private float _weightSpeed;
        private float _speed;
        private float _speedVelocity;

        public HeadBob(FirstPersonViewMotionConfiguration configuration) =>
            _configuration = configuration;

        // How strong the bob is now, 0 standing to 1 at the walking speed and above.
        public float Weight => _weight;

        // planarSpeed: the body's speed along the ground; isSupported: it stands on something (no bob in the air).
        public CameraViewMotionPose Advance(float planarSpeed, bool isSupported, float deltaTime) {
            // The body's speed shakes from frame to frame; the step rate follows a smoothed speed so the bob does not jerk.
            _speed = Mathf.SmoothDamp(_speed, planarSpeed, ref _speedVelocity, _configuration.BobSmoothSeconds,
                Mathf.Infinity, deltaTime);
            planarSpeed = _speed;

            float run = Mathf.InverseLerp(_configuration.WalkSpeed, _configuration.RunSpeed, planarSpeed);
            float stepLength = Mathf.Lerp(_configuration.WalkStepLength, _configuration.RunStepLength, run);
            float height = Mathf.Lerp(_configuration.WalkBobHeight, _configuration.RunBobHeight, run);
            float sway = Mathf.Lerp(_configuration.WalkBobSway, _configuration.RunBobSway, run);

            float target = isSupported ? Mathf.Clamp01(planarSpeed / _configuration.WalkSpeed) : 0f;
            _weight = Mathf.SmoothDamp(_weight, target, ref _weightSpeed, _configuration.BobSmoothSeconds,
                Mathf.Infinity, deltaTime);

            // One step is half a turn of the phase: the rise and sink runs at twice the sway's rate.
            if (isSupported)
                _phase = Mathf.Repeat(_phase + planarSpeed * deltaTime * Mathf.PI / stepLength, 2f * Mathf.PI);

            Vector3 offset = new(Mathf.Sin(_phase) * sway, Mathf.Sin(_phase * 2f) * height, 0f);
            return new CameraViewMotionPose(offset * _weight, Vector3.zero);
        }

        public void Reset() {
            _phase = 0f;
            _weight = 0f;
            _weightSpeed = 0f;
            _speed = 0f;
            _speedVelocity = 0f;
        }
    }
}
