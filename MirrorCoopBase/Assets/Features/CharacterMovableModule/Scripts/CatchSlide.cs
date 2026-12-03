namespace Features.CharacterMovableModule.Scripts {
    // When a body the ship caught in the air brakes softly. The catch arms the slide; it starts on the first step the
    // movement drives the body on the ground (the drift ends only when the server sees the body aboard, and the body
    // may still fall onto the deck), so its time is spent on the deck, not in the air. It ends after its seconds, or
    // once the body has no speed above what the walk wants, and then the walk's own brake is back.
    // A copy on another peer slides while the owner's packets say its slide brakes (Follow).
    public sealed class CatchSlide {
        private bool _isArmed;
        private bool _hasStarted;
        private float _seconds;
        private float _endTime;

        // The soft brake of the slide, meters per second squared.
        public float Deceleration { get; private set; }

        // Whether the last step's planar braking was the slide's.
        public bool IsSliding { get; private set; }

        public void Arm(float deceleration, float seconds) {
            _isArmed = true;
            _hasStarted = false;
            _seconds = seconds;
            Deceleration = deceleration;
        }

        // The body drifts again (or is gone): a slide armed by an older catch must not wait for some later landing.
        public void Cancel() {
            _isArmed = false;
            IsSliding = false;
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
