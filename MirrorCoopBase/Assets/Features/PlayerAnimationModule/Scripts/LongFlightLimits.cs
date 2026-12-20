namespace Features.PlayerAnimationModule {
    // The numbers a long flight is judged by (PlayerAnimationConfiguration, "Long flight").
    public readonly struct LongFlightLimits {
        public float MinSeconds { get; }
        public float LandingSeconds { get; }
        public float MinSpeed { get; }
        public float LaunchSeconds { get; }

        public LongFlightLimits(float minSeconds, float landingSeconds, float minSpeed, float launchSeconds) {
            MinSeconds = minSeconds;
            LandingSeconds = landingSeconds;
            MinSpeed = minSpeed;
            LaunchSeconds = launchSeconds;
        }
    }
}
