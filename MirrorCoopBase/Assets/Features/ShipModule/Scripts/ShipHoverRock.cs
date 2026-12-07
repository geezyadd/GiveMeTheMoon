using UnityEngine;

namespace Features.ShipModule.Scripts {
    // A ship in flight that has slowed to a stop hangs in the air and rocks gently like a moored boat: a slow roll from
    // side to side and a slower, smaller pitch. It fades in when the ship stops and out when it moves, turns or lands.
    public sealed class ShipHoverRock {
        private const float PITCH_PHASE = 1.3f;
        private const float STILL_TURN = 0.05f;

        private float _time;
        private float _weight;

        public float Weight => _weight;

        public void Reset() {
            _time = 0f;
            _weight = 0f;
        }

        // canRock: the ship cruises (not taking off or landing). speed: its own cruise speed; turn: the helm turn, -1..1.
        public void Step(bool canRock, float speed, float turn, ShipFlightSettings settings, float dt) {
            if (settings == null || dt <= 0f)
                return;

            bool still = canRock && speed < settings.HoverRockMaxSpeed && Mathf.Abs(turn) < STILL_TURN;
            _weight = Mathf.MoveTowards(_weight, still ? 1f : 0f, dt / settings.HoverRockFadeSeconds);
            _time = _weight > 0f ? _time + dt : 0f;
        }

        // The rocking now, as a turn on top of the ship's flight rotation.
        public Quaternion Offset(ShipFlightSettings settings) {
            if (settings == null || _weight <= 0f)
                return Quaternion.identity;

            float fade = Mathf.SmoothStep(0f, 1f, _weight);
            float roll = settings.HoverRockRollDegrees * Wave(settings.HoverRockRollSeconds, 0f);
            float pitch = settings.HoverRockPitchDegrees * Wave(settings.HoverRockPitchSeconds, PITCH_PHASE);
            return Quaternion.Euler(pitch * fade, 0f, roll * fade);
        }

        private float Wave(float seconds, float phase) =>
            Mathf.Sin(_time / seconds * 2f * Mathf.PI + phase);
    }
}
