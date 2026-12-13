using UnityEngine;

namespace Features.WeaponModule.Scripts.Feel {
    // A melee weapon's swing as an angle over time: a quick wind-up back, a fast strike forward past rest, then a
    // slower return to rest. The strike lands once, when the strike phase ends. Degrees are a pitch round the grip:
    // negative raises the head, positive brings it down.
    public sealed class MeleeSwing {
        private readonly float _windUpSeconds;
        private readonly float _strikeSeconds;
        private readonly float _recoverSeconds;
        private readonly float _windUpDegrees;
        private readonly float _strikeDegrees;

        private float _time = float.PositiveInfinity;

        public MeleeSwing(float windUpSeconds, float strikeSeconds, float recoverSeconds, float windUpDegrees,
            float strikeDegrees) {
            _windUpSeconds = Mathf.Max(windUpSeconds, 0.001f);
            _strikeSeconds = Mathf.Max(strikeSeconds, 0.001f);
            _recoverSeconds = Mathf.Max(recoverSeconds, 0.001f);
            _windUpDegrees = windUpDegrees;
            _strikeDegrees = strikeDegrees;
        }

        public float Angle { get; private set; }
        public bool IsSwinging => _time < LandSeconds + _recoverSeconds;
        public float LandSeconds => _windUpSeconds + _strikeSeconds;

        public void Start() =>
            _time = 0f;

        // Moves the swing on; true on the step the strike lands.
        public bool Advance(float deltaTime) {
            if (IsSwinging == false) {
                Angle = 0f;
                return false;
            }

            float before = _time;
            _time += deltaTime;
            Angle = AngleAt(_time);
            return before < LandSeconds && _time >= LandSeconds;
        }

        private float AngleAt(float time) {
            if (time < _windUpSeconds)
                return Mathf.Lerp(0f, _windUpDegrees, Mathf.SmoothStep(0f, 1f, time / _windUpSeconds));

            if (time < LandSeconds) {
                float strike = (time - _windUpSeconds) / _strikeSeconds;
                return Mathf.Lerp(_windUpDegrees, _strikeDegrees, strike * strike);
            }

            float recover = Mathf.Clamp01((time - LandSeconds) / _recoverSeconds);
            return Mathf.Lerp(_strikeDegrees, 0f, Mathf.SmoothStep(0f, 1f, recover));
        }
    }
}
