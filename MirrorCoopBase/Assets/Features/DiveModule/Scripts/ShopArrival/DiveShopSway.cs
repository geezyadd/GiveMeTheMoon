using UnityEngine;

namespace Features.DiveModule.ShopArrival {
    // A weight on a soft spring: it follows where it is pulled late, swings a little past and calms down.
    public sealed class DiveShopSway {
        private readonly float _stiffness;
        private readonly float _drag;
        private float _speed;

        public float Value { get; private set; }

        public DiveShopSway(float swaysPerSecond, float damping) {
            float angular = 2f * Mathf.PI * swaysPerSecond;
            _stiffness = angular * angular;
            _drag = 2f * damping * angular;
        }

        // The spring holds it at a target.
        public void Advance(float target, float deltaTime) =>
            Push(target * _stiffness, deltaTime);

        // The spring holds it at zero and something pushes it, an acceleration.
        public void Push(float acceleration, float deltaTime) {
            _speed += (acceleration - Value * _stiffness - _speed * _drag) * deltaTime;
            Value += _speed * deltaTime;
        }
    }
}
