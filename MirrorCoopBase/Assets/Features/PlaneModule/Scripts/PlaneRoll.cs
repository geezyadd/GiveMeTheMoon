using UnityEngine;

namespace Features.PlaneModule {
    // The barrel roll: the plane spins around its nose while the pilot holds a side and comes back upright once they let
    // go, on round or back, whichever its spin carries it nearer to.
    public sealed class PlaneRoll {
        private const float FULL_TURN = 360f;

        private readonly PlaneFlightSettings _settings;

        private float _speed;

        public PlaneRoll(PlaneFlightSettings settings) =>
            _settings = settings;

        // Degrees around the nose, to the left like a rotation around Z; 0 is upright.
        public float Angle { get; private set; }

        // The side is -1 (left) to 1 (right), 0 with nothing held.
        public void Step(float side, float deltaTime) {
            _speed = side != 0f
                ? Mathf.MoveTowards(_speed, -side * _settings.RollDegreesPerSecond, _settings.RollAcceleration * deltaTime)
                : ReturnSpeed(deltaTime);
            Angle += _speed * deltaTime;
            // Whole turns are dropped, so that a long spin does not lose precision.
            Angle = Mathf.Repeat(Angle + FULL_TURN * 0.5f, FULL_TURN) - FULL_TURN * 0.5f;
        }

        private float ReturnSpeed(float deltaTime) {
            float stiffness = _settings.RollReturnStiffness;
            float restingAngle = Angle + _speed / stiffness;
            float upright = Mathf.Round(restingAngle / FULL_TURN) * FULL_TURN;
            float pull = (upright - Angle) * stiffness * stiffness - 2f * _settings.RollReturnDamping * stiffness * _speed;
            return Mathf.Clamp(_speed + pull * deltaTime, -_settings.RollDegreesPerSecond, _settings.RollDegreesPerSecond);
        }
    }
}
