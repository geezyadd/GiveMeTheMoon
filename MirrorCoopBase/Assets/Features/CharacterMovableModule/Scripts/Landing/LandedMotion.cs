namespace Features.CharacterMovableModule.Scripts.Landing {
    // How long a landed body stands, slides and runs its speed out. A slide goes over into the run once it is slow enough,
    // nothing brakes it any more (the player runs on with the keys) or it hit something and lost its speed. A run is over when the player walks or the body
    // has stopped.
    public sealed class LandedMotion {
        private readonly FloorLandingConfiguration _configuration;

        private float _phaseSeconds;
        private float _minSeconds;
        private bool _isGettingUp;
        private float _airSeconds;

        public LandedMotion(FloorLandingConfiguration configuration) =>
            _configuration = configuration;

        public FloorLandingEnd Phase { get; private set; }
        public bool IsOver { get; private set; }
        public float SlideBraking => FloorLandingRule.SlideBraking(_phaseSeconds, _configuration.SlideStartBraking,
            _configuration.SlideEndBraking, _configuration.SlideBrakeRampSeconds);

        public void Begin(FloorLandingEnd end, bool isAfterFlip) {
            IsOver = false;
            _airSeconds = 0f;
            _isGettingUp = false;
            float landSeconds = isAfterFlip ? _configuration.FlipLandSeconds : _configuration.LandSeconds;
            Enter(end, end == FloorLandingEnd.Slide ? _configuration.SlideMinSeconds : landSeconds);
        }

        // One physics step. speed: along the floor; isBraking: the soft brake of the landing still works.
        public void Step(float speed, bool isWalking, bool isBraking, bool isSupported, float deltaTime) {
            _phaseSeconds += deltaTime;
            _airSeconds = isSupported ? 0f : _airSeconds + deltaTime;
            // A bump does not end the landing, a jump or the floor's edge does.
            if (Phase != FloorLandingEnd.Stand && _airSeconds >= _configuration.LandedAirSeconds) {
                IsOver = true;
                return;
            }

            // The player takes the run over at once, but not before the body is up.
            if (Phase == FloorLandingEnd.Run && isWalking && _isGettingUp == false) {
                IsOver = true;
                return;
            }

            bool isSlideLost = Phase == FloorLandingEnd.Slide && speed < _configuration.SlideLostSpeed;
            if (_phaseSeconds < _minSeconds && isSlideLost == false)
                return;

            if (Phase == FloorLandingEnd.Slide) {
                if (speed <= _configuration.SlideEndSpeed || isBraking == false) {
                    _isGettingUp = true;
                    Enter(FloorLandingEnd.Run, _configuration.GetUpSeconds);
                }

                return;
            }

            IsOver = Phase == FloorLandingEnd.Stand || isWalking || isBraking == false
                     || speed < _configuration.RunOutMinSpeed;
        }

        private void Enter(FloorLandingEnd phase, float minSeconds) {
            Phase = phase;
            _phaseSeconds = 0f;
            _minSeconds = minSeconds;
        }
    }
}
