using System;
using UnityEngine;

namespace Features.DioramaModule.Level {
    // How the crate follows the hand that carries it: quick and swinging, but slow and level under a rider. In the level's axes.
    [Serializable]
    public sealed class DioramaCrateCarry {
        private const float TILTS_PER_SECOND = 12f;

        [SerializeField, Min(0.01f)] private float _smoothSeconds = 0.09f;
        [SerializeField] private float _swingDegreesPerSpeed = 1.6f;
        [SerializeField] private float _maxSwingDegrees = 22f;
        [Header("With a player on it")]
        [SerializeField, Min(0.01f)] private float _riddenSmoothSeconds = 0.35f;
        [SerializeField, Min(0.5f)] private float _riddenMaxSpeed = 6f;
        [SerializeField] private float _riddenMaxSwingDegrees = 3f;

        private Vector3 _velocity;

        public float RiddenMaxSpeed => _riddenMaxSpeed;

        public void Restart() =>
            _velocity = Vector3.zero;

        public Pose Step(Pose from, Vector3 target, bool isRidden, float deltaTime) {
            float seconds = isRidden ? _riddenSmoothSeconds : _smoothSeconds;
            float maxSpeed = isRidden ? _riddenMaxSpeed : Mathf.Infinity;
            Vector3 position = Vector3.SmoothDamp(from.position, target, ref _velocity, seconds, maxSpeed, deltaTime);
            float most = isRidden ? _riddenMaxSwingDegrees : _maxSwingDegrees;
            float swing = Mathf.Clamp(_velocity.x * _swingDegreesPerSpeed, -most, most);
            float lean = Mathf.Clamp(-_velocity.z * _swingDegreesPerSpeed, -most, most);
            Quaternion tilt = Quaternion.Euler(lean, 0f, swing);
            return new Pose(position, Quaternion.Slerp(from.rotation, tilt, TILTS_PER_SECOND * deltaTime));
        }
    }
}
