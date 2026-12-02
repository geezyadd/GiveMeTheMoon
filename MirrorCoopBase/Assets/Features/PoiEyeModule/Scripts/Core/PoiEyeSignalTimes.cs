namespace Features.PoiEyeModule.Core {
    // How long each signal lasts (green and red at random between their bounds), and how long the path must be empty
    // before the eye falls asleep, s.
    public readonly struct PoiEyeSignalTimes {
        public float GreenMinSeconds { get; }
        public float GreenMaxSeconds { get; }
        public float YellowSeconds { get; }
        public float RedMinSeconds { get; }
        public float RedMaxSeconds { get; }
        public float SleepAfterSeconds { get; }

        public PoiEyeSignalTimes(float greenMinSeconds, float greenMaxSeconds, float yellowSeconds, float redMinSeconds, float redMaxSeconds,
                                 float sleepAfterSeconds) {
            GreenMinSeconds = greenMinSeconds;
            GreenMaxSeconds = greenMaxSeconds;
            YellowSeconds = yellowSeconds;
            RedMinSeconds = redMinSeconds;
            RedMaxSeconds = redMaxSeconds;
            SleepAfterSeconds = sleepAfterSeconds;
        }
    }
}
