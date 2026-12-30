using System;
using UnityEngine;

namespace Features.DioramaModule.Claw {
    // How the claw gets to where it is meant to be: soft enough for a player in it, sideways and up and down.
    [Serializable]
    public sealed class DioramaClawMotion {
        [SerializeField, Min(0.01f)] private float _smoothSeconds = 0.18f;
        [SerializeField, Min(0.5f)] private float _sideSpeed = 4f;
        [SerializeField, Min(0.5f)] private float _liftSpeed = 4.5f;
        [SerializeField, Min(0.5f)] private float _liftAcceleration = 9f;

        private Vector2 _sideVelocity;
        private float _lift;

        public Vector2 SideVelocity => _sideVelocity;

        public Vector3 Step(Vector3 from, Vector2 spot, float height, float deltaTime) {
            Vector2 side = Vector2.SmoothDamp(new Vector2(from.x, from.z), spot, ref _sideVelocity, _smoothSeconds,
                _sideSpeed, deltaTime);
            float distance = Mathf.Abs(height - from.y);
            float brakingSpeed = Mathf.Sqrt(2f * _liftAcceleration * distance);
            _lift = Mathf.Min(_lift + _liftAcceleration * deltaTime, _liftSpeed, brakingSpeed);
            float next = Mathf.MoveTowards(from.y, height, Mathf.Max(_lift, 0.05f) * deltaTime);
            if (Mathf.Abs(height - next) < 0.005f) {
                next = height;
                _lift = 0f;
            }

            return new Vector3(side.x, next, side.y);
        }
    }
}
