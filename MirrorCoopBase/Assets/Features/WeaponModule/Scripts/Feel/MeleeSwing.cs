using UnityEngine;

namespace Features.WeaponModule.Scripts.Feel {
    // A melee weapon's swing as an angle over time: a quick wind-up back, a fast strike forward past rest, a short
    // hold down there (a physical arm lags the swing and needs it to get down), then a slower return to rest. The
    // strike lands once, when the hold ends. Degrees are a pitch round the grip:
    // negative raises the head, positive brings it down.
    public sealed class MeleeSwing {
        private readonly float _windUpSeconds;
        private readonly float _strikeSeconds;
        private readonly float _holdSeconds;
        private readonly float _recoverSeconds;
        private readonly float _windUpDegrees;
        private readonly float _strikeDegrees;

        private float _time = float.PositiveInfinity;

        public MeleeSwing(float windUpSeconds, float strikeSeconds, float holdSeconds, float recoverSeconds,
            float windUpDegrees, float strikeDegrees) {
            _windUpSeconds = Mathf.Max(windUpSeconds, 0.001f);
            _strikeSeconds = Mathf.Max(strikeSeconds, 0.001f);
            _holdSeconds = Mathf.Max(holdSeconds, 0f);
            _recoverSeconds = Mathf.Max(recoverSeconds, 0.001f);
            _windUpDegrees = windUpDegrees;
            _strikeDegrees = strikeDegrees;
        }

        public float Angle { get; private set; }
        public bool IsSwinging => _time < LandSeconds + _recoverSeconds;
        public float LandSeconds => StrikeEndSeconds + _holdSeconds;
        private float StrikeEndSeconds => _windUpSeconds + _strikeSeconds;

        // How far the arm reaches for the current angle, as a share of its usual reach: on the wind-up the elbow bends
        // (down to 1 - bend at the full wind-up), on the strike it straightens (up to 1 + extend at the full strike).
        public float ReachScale(float bend, float extend) {
            if (Angle < 0f && _windUpDegrees < 0f)
                return 1f - bend * Mathf.Clamp01(Angle / _windUpDegrees);

            if (Angle > 0f && _strikeDegrees > 0f)
                return 1f + extend * Mathf.Clamp01(Angle / _strikeDegrees);

            return 1f;
        }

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

            if (time < StrikeEndSeconds) {
                float strike = (time - _windUpSeconds) / _strikeSeconds;
                return Mathf.Lerp(_windUpDegrees, _strikeDegrees, strike * strike);
            }

            if (time < LandSeconds)
                return _strikeDegrees;

            float recover = Mathf.Clamp01((time - LandSeconds) / _recoverSeconds);
            return Mathf.Lerp(_strikeDegrees, 0f, Mathf.SmoothStep(0f, 1f, recover));
        }
    }
}
