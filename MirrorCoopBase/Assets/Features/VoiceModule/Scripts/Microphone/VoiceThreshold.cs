namespace Features.VoiceModule.Microphone {
    // Open while the microphone is at least as loud as the threshold, and for a while after, so the quiet ends of
    // words and the short gaps between them are not cut.
    public sealed class VoiceThreshold {
        private readonly float _holdSeconds;

        private float _openSecondsLeft;

        public VoiceThreshold(float holdSeconds) =>
            _holdSeconds = holdSeconds;

        // Takes the next piece of sound, this loud and this long. True: it may be heard.
        public bool Advance(float decibels, float thresholdDecibels, float seconds) {
            if (decibels >= thresholdDecibels) {
                _openSecondsLeft = _holdSeconds;
                return true;
            }

            _openSecondsLeft -= seconds;
            return _openSecondsLeft > 0f;
        }

        public void Close() =>
            _openSecondsLeft = 0f;
    }
}
