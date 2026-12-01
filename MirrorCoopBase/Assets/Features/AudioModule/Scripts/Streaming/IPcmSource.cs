namespace Features.AudioModule {
    // Live mono sound (a voice) an FMOD programmer instrument plays.
    public interface IPcmSource {
        public int SampleRate { get; }

        // Fills the first count samples of the buffer, with silence where there is nothing to play. Called on FMOD's
        // threads: it must not block or touch Unity objects.
        public void Read(float[] buffer, int count);
    }
}
