namespace Features.PlayerAnimationModule {
    // Whether a flight shows the flight dance: at once when it starts, if what is left of it is long enough to be worth
    // it, until just before the landing (before the touch, so the body is out of its flight pose by then). A body that
    // has not picked up speed within the launch time is stuck, not flying, and waits for the speed.
    public sealed class LongFlight {
        private bool _isLong;
        private float _slowSeconds;

        // secondsLeft: how long the body still has to fly; 0 when nobody knows of a flight.
        public bool Step(bool isFlying, float secondsLeft, float speed, LongFlightLimits limits, float deltaTime) {
            float neededSeconds = _isLong ? limits.LandingSeconds : limits.MinSeconds;
            if (isFlying == false || secondsLeft <= 0f || secondsLeft < neededSeconds) {
                Reset();
                return false;
            }

            _slowSeconds = speed < limits.MinSpeed ? _slowSeconds + deltaTime : 0f;
            _isLong = _slowSeconds <= limits.LaunchSeconds;
            return _isLong;
        }

        public void Reset() {
            _isLong = false;
            _slowSeconds = 0f;
        }
    }
}
