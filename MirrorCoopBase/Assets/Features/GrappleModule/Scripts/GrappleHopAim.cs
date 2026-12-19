namespace Features.GrappleModule {
    // Tells when a player standing on one rock has kept the crosshair on another long enough to hop to it, so a passing
    // glance off the rock it bores does not throw it away. Rocks by net id; 0 is none.
    public sealed class GrappleHopAim {
        private uint _aimedRock;
        private float _aimedSeconds;

        public bool Step(uint standingRock, uint aimedRock, float deltaTime, float holdSeconds) {
            bool isOther = aimedRock != 0 && aimedRock != standingRock;
            if (isOther == false || aimedRock != _aimedRock) {
                _aimedRock = isOther ? aimedRock : 0;
                _aimedSeconds = 0f;
                return false;
            }

            _aimedSeconds += deltaTime;
            if (_aimedSeconds < holdSeconds)
                return false;

            Reset();
            return true;
        }

        public void Reset() {
            _aimedRock = 0;
            _aimedSeconds = 0f;
        }
    }
}
