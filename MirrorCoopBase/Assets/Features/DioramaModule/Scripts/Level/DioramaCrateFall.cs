using UnityEngine;

namespace Features.DioramaModule.Level {
    // The crate's way down: it falls, the water slows it, and it stops on what is under it.
    public sealed class DioramaCrateFall {
        private readonly float _gravity;
        private readonly float _sinkSpeed;
        private float _speed;

        public DioramaCrateFall(float gravity, float sinkSpeed) {
            _gravity = gravity;
            _sinkSpeed = sinkSpeed;
        }

        public void Restart() =>
            _speed = 0f;

        public float Step(float height, float restHeight, float waterHeight, float maxSpeed, float deltaTime) {
            _speed = Mathf.Min(_speed + _gravity * deltaTime, maxSpeed);
            if (height < waterHeight)
                _speed = Mathf.Min(_speed, _sinkSpeed);

            return Mathf.Max(restHeight, height - _speed * deltaTime);
        }
    }
}
