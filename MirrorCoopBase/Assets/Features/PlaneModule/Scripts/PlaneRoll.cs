using UnityEngine;

namespace Features.PlaneModule {
    // The barrel roll: while the pilot holds a side, the plane gathers its spin around the nose along a curve. Let go in a
    // fast spin, it finishes the round and eases out upright; after a short press it eases back.
    public sealed class PlaneRoll {
        private const float FULL_TURN = 360f;

        private readonly PlaneFlightSettings _settings;

        private float _speed;
        private float _side;
        private float _speedAtPress;
        private float _heldSeconds;
        private float _upright;

        public PlaneRoll(PlaneFlightSettings settings) =>
            _settings = settings;

        // Degrees around the nose, to the left like a rotation around Z; whole turns are upright.
        public float Angle { get; private set; }

        // The side is -1 (left) to 1 (right), 0 with nothing held.
        public void Step(float side, float deltaTime) {
            if (side != _side)
                Begin(side);

            _speed = side != 0f ? HeldSpeed(deltaTime) : ReturnSpeed(deltaTime);
            Angle += _speed * deltaTime;
            // Whole turns are dropped, so that a long spin does not lose precision.
            if (side != 0f)
                Angle = Mathf.Repeat(Angle + FULL_TURN * 0.5f, FULL_TURN) - FULL_TURN * 0.5f;
        }

        private void Begin(float side) {
            _side = side;
            _speedAtPress = _speed;
            _heldSeconds = 0f;
            if (side == 0f)
                _upright = FindUpright();
        }

        private float HeldSpeed(float deltaTime) {
            _heldSeconds += deltaTime;
            float share = _settings.RollSpeedUp.Evaluate(Mathf.Clamp01(_heldSeconds / _settings.RollSpeedUpSeconds));
            return Mathf.Lerp(_speedAtPress, -_side * _settings.RollDegreesPerSecond, share);
        }

        // Where it comes to rest. A fast spin never turns back: it takes the next upright it can still stop at.
        private float FindUpright() {
            float restingAngle = Angle + _speed / _settings.RollReturnStiffness;
            if (Mathf.Abs(_speed) < _settings.RollDegreesPerSecond * _settings.RollFinishFromShare)
                return Mathf.Round(restingAngle / FULL_TURN) * FULL_TURN;

            return (_speed > 0f ? Mathf.Ceil(restingAngle / FULL_TURN) : Mathf.Floor(restingAngle / FULL_TURN)) * FULL_TURN;
        }

        private float ReturnSpeed(float deltaTime) {
            float stiffness = _settings.RollReturnStiffness;
            float pull = (_upright - Angle) * stiffness * stiffness - 2f * stiffness * _speed;
            return Mathf.Clamp(_speed + pull * deltaTime, -_settings.RollDegreesPerSecond, _settings.RollDegreesPerSecond);
        }
    }
}
