namespace Features.WatcherModule.Core {
    // The tail's spring numbers (WatcherConfiguration).
    public readonly struct WatcherTailSpringLimits {
        public float Stiffness { get; }
        public float Damping { get; }
        public float MaxLag { get; }

        public WatcherTailSpringLimits(float stiffness, float damping, float maxLag) {
            Stiffness = stiffness;
            Damping = damping;
            MaxLag = maxLag;
        }
    }
}
