namespace Features.PoiFakeCardsModule.Core {
    // The riddle's times, seconds: the fake card's fuse and how long after a wrong press the next set shows.
    public readonly struct PoiFakeCardsTimes {
        public float FuseSeconds { get; }
        public float NewSetDelaySeconds { get; }

        public PoiFakeCardsTimes(float fuseSeconds, float newSetDelaySeconds) {
            FuseSeconds = fuseSeconds;
            NewSetDelaySeconds = newSetDelaySeconds;
        }
    }
}
