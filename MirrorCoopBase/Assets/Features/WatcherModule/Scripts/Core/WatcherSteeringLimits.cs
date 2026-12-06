namespace Features.WatcherModule.Core {
    // The numbers one flight step steers by (from WatcherConfiguration; the top speed differs with a parcel).
    public readonly struct WatcherSteeringLimits {
        public float MaxSpeed { get; }
        public float Acceleration { get; }
        public float TurnRateRadians { get; }
        public float SlowDownDistance { get; }
        public float WeaveShare { get; }
        public float WeaveFadeDistance { get; }

        public WatcherSteeringLimits(float maxSpeed, float acceleration, float turnRateRadians, float slowDownDistance,
                                     float weaveShare, float weaveFadeDistance) {
            MaxSpeed = maxSpeed;
            Acceleration = acceleration;
            TurnRateRadians = turnRateRadians;
            SlowDownDistance = slowDownDistance;
            WeaveShare = weaveShare;
            WeaveFadeDistance = weaveFadeDistance;
        }
    }
}
