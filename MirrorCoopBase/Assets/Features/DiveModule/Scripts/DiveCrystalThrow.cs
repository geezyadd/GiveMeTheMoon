using UnityEngine;

namespace Features.DiveModule {
    // How one crystal leaves a broken rock: from where, how fast, and when and how long it flies into the player.
    public readonly struct DiveCrystalThrow {
        public Vector3 Origin { get; }
        public Vector3 Velocity { get; }
        public Vector3 SpinDegreesPerSecond { get; }
        public float SlowdownSeconds { get; }
        public float HoldSeconds { get; }
        public float FlySeconds { get; }

        public DiveCrystalThrow(Vector3 origin, Vector3 velocity, Vector3 spinDegreesPerSecond, float slowdownSeconds,
            float holdSeconds, float flySeconds) {
            Origin = origin;
            Velocity = velocity;
            SpinDegreesPerSecond = spinDegreesPerSecond;
            SlowdownSeconds = slowdownSeconds;
            HoldSeconds = holdSeconds;
            FlySeconds = flySeconds;
        }
    }
}
