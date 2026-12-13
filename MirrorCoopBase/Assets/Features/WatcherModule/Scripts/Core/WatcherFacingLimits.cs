namespace Features.WatcherModule.Core {
    // How the body turns to its course: how quickly, how far it banks into a turn and pitches up or down.
    public readonly struct WatcherFacingLimits {
        public float Sharpness { get; }
        public float BankPerDegree { get; }
        public float MaxBankDegrees { get; }
        public float MaxPitchDegrees { get; }

        public WatcherFacingLimits(float sharpness, float bankPerDegree, float maxBankDegrees, float maxPitchDegrees) {
            Sharpness = sharpness;
            BankPerDegree = bankPerDegree;
            MaxBankDegrees = maxBankDegrees;
            MaxPitchDegrees = maxPitchDegrees;
        }
    }
}
