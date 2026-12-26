namespace Features.CharacterMovableModule.Scripts {
    // When a body the ship caught in the air brakes softly. The catch arms the slide; it starts on the first step the
    // movement drives the body on the ground (the drift ends only when the server sees the body aboard, and the body
    // may still fall onto the deck), so its time is spent on the deck, not in the air. It ends after its seconds, or
    // once the body has no speed above what the walk wants, and then the walk's own brake is back.
    // A slide may be armed so that the player takes it over: from the first walk key its excess is braked harder, and once
    // the key is let go it is over for good, so the body stops as after any walk.
    // A copy on another peer slides while the owner's packets say its slide brakes (Follow).
    public sealed class CatchSlide {
        private bool _isArmed;
        private bool _hasStarted;
        private bool _isTakenOver;
        private float _takeOverDeceleration;
        private float _seconds;
        private float _endTime;

        // The soft brake of the slide, meters per second squared.
        public float Deceleration { get; private set; }

        // Whether the last step's planar braking was the slide's.
        public bool IsSliding { get; private set; }

        // takeOverDeceleration: the brake once the player walks; 0: the keys do not end the slide.
        public void Arm(float deceleration, float seconds, float takeOverDeceleration = 0f) {
            _isArmed = true;
            _isTakenOver = false;
            _takeOverDeceleration = takeOverDeceleration;
            _hasStarted = false;
            _seconds = seconds;
            Deceleration = deceleration;
        }

        // The body drifts again (or is gone): a slide armed by an older catch must not wait for some later landing.
        public void Cancel() {
            _isArmed = false;
            IsSliding = false;
        }

        // Every step before Step: whether the player walks.
        public void SetWalking(bool isWalking) {
            if (_isArmed == false || _takeOverDeceleration <= 0f)
                return;

            if (isWalking) {
                _isTakenOver = true;
                Deceleration = _takeOverDeceleration;
            }
            else if (_isTakenOver) {
                Cancel();
            }
        }

        // On a copy: armed while the owner's slide brakes, cancelled once it does not. The copy's own step still waits
        // for its body to be on the ground and ends on its own when it has no speed above the walk.
        public void Follow(bool ownerSlides, float deceleration, float seconds) {
            if (ownerSlides == false) {
                Cancel();
                return;
            }

            if (_isArmed == false)
                Arm(deceleration, seconds);
        }

        // One movement step at this time: whether its planar braking is the slide's. hasExcess: the body moves faster
        // than the walk wants (CatchSlideMotion.HasExcess).
        public bool Step(float time, bool isSupported, bool hasExcess) {
            IsSliding = Advance(time, isSupported, hasExcess);
            return IsSliding;
        }

        private bool Advance(float time, bool isSupported, bool hasExcess) {
            if (_isArmed == false)
                return false;

            if (_hasStarted == false) {
                if (isSupported == false)
                    return false;

                _hasStarted = true;
                _endTime = time + _seconds;
            }

            if (time < _endTime && hasExcess)
                return true;

            _isArmed = false;
            return false;
        }
    }
}
