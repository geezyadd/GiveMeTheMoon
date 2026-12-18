namespace Features.PlayerAnimationModule {
    // Whether a flight counts as a long one: the body has flown fast for the whole delay with nothing to land on soon.
    // It ends at once when a landing is near (before the touch, so the body is out of its flight pose by then), when the
    // body slows down or when it no longer flies; after that the whole delay is needed again.
    public sealed class LongFlight {
        private float _secondsInFlight;

        public bool Step(bool isFlying, float speed, bool isLandingSoon, float minSpeed, float delaySeconds, float deltaTime) {
            if (isFlying == false || isLandingSoon || speed < minSpeed) {
                _secondsInFlight = 0f;
                return false;
            }

            _secondsInFlight += deltaTime;
            return _secondsInFlight >= delaySeconds;
        }

        public void Reset() =>
            _secondsInFlight = 0f;
    }
}
