namespace Features.VoiceModule.Microphone {
    // How loud the local player's microphone is right now, decibels, after the noise suppression. Written on
    // Dissonance's audio thread, read on the main one.
    public sealed class MicrophoneLevelModel {
        private volatile float _decibels = MicrophoneLevel.SILENCE;

        public float Decibels {
            get => _decibels;
            set => _decibels = value;
        }
    }
}
