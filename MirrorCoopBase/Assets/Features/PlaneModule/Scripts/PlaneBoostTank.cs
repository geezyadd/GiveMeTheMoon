using UnityEngine;

namespace Features.PlaneModule {
    // How much of the boost the pilot has left, in seconds. Held it runs down, let go it stays and then slowly comes back.
    // Run dry, it has to be let go before it goes again.
    public sealed class PlaneBoostTank {
        private readonly PlaneSkillSettings _settings;
        private float _left;
        private float _capacity;
        private float _notHeldSeconds;
        private bool _isSpent;

        public float Share => _capacity > 0f ? _left / _capacity : 0f;
        public bool IsThere => _capacity > 0f;

        public PlaneBoostTank(PlaneSkillSettings settings) =>
            _settings = settings;

        public void Fill(float capacity) {
            _capacity = capacity;
            _left = capacity;
            _isSpent = false;
            _notHeldSeconds = 0f;
        }

        // True: the plane boosts in this step.
        public bool Step(bool isHeld, float deltaTime) {
            if (isHeld == false) {
                _isSpent = false;
                _notHeldSeconds += deltaTime;
                if (_notHeldSeconds >= _settings.BoostBackAfterSeconds)
                    _left = Mathf.Min(_capacity, _left + _settings.BoostBackPerSecond * deltaTime);
                return false;
            }

            _notHeldSeconds = 0f;
            if (_isSpent || _left <= 0f)
                return false;

            _left = Mathf.Max(0f, _left - deltaTime);
            _isSpent = _left <= 0f;
            return true;
        }
    }
}
