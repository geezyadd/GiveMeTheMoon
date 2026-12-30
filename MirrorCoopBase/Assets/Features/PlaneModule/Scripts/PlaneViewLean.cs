using UnityEngine;

namespace Features.PlaneModule {
    // How far the pilot's view leans into the turn: a little to the side of a held barrel roll and with the plane's bank. It
    // never goes round with the plane.
    public sealed class PlaneViewLean {
        private readonly PlaneViewLeanSettings _settings;

        private float _speed;

        public PlaneViewLean(PlaneViewLeanSettings settings) =>
            _settings = settings;

        // Around the view's forward, to the left like a rotation around Z.
        public float Degrees { get; private set; }

        // The side is -1 (left) to 1 (right); the bank is the plane's, degrees, plus to the left.
        public void Step(float rollSide, float bank, float deltaTime) {
            if (deltaTime <= 0f)
                return;

            float wanted = Mathf.Clamp(bank * _settings.BankShare - rollSide * _settings.RollDegrees, -_settings.MostDegrees, _settings.MostDegrees);
            Degrees = Mathf.SmoothDamp(Degrees, wanted, ref _speed, _settings.Seconds, Mathf.Infinity, deltaTime);
        }
    }
}
