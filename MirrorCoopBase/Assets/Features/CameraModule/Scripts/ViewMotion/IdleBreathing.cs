using UnityEngine;

namespace Features.CameraModule.Scripts.ViewMotion {
    // A slow rise and sink of the standing view with a light nod on a period of its own, so it never looks mechanical.
    public sealed class IdleBreathing {
        private readonly FirstPersonViewMotionConfiguration _configuration;
        private float _time;

        public IdleBreathing(FirstPersonViewMotionConfiguration configuration) =>
            _configuration = configuration;

        public CameraViewMotionPose Advance(float deltaTime) {
            _time += deltaTime;
            float height = Mathf.Sin(_time * 2f * Mathf.PI / _configuration.BreathPeriod) * _configuration.BreathHeight;
            float pitch = Mathf.Sin(_time * 2f * Mathf.PI / _configuration.BreathPitchPeriod) * _configuration.BreathPitch;
            // Breathing in lifts the view and tips it a little up (a negative pitch looks up).
            return new CameraViewMotionPose(new Vector3(0f, height, 0f), new Vector3(-pitch, 0f, 0f));
        }
    }
}
