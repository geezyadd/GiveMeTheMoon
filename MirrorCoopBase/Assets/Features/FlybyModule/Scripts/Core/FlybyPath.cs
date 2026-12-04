using UnityEngine;

namespace Features.FlybyModule.Scripts.Core {
    // A pass in the ship's frame: the offset from the ship's position at the start and the velocity relative to it
    // (fixed at the start, so a turning ship does not drag the pass round), done after the duration.
    public readonly struct FlybyPath {
        public Vector3 StartOffset { get; }
        public Vector3 RelativeVelocity { get; }
        public float DurationSeconds { get; }

        public FlybyPath(Vector3 startOffset, Vector3 relativeVelocity, float durationSeconds) {
            StartOffset = startOffset;
            RelativeVelocity = relativeVelocity;
            DurationSeconds = durationSeconds;
        }

        public Vector3 OffsetAt(float elapsedSeconds) =>
            StartOffset + RelativeVelocity * Mathf.Clamp(elapsedSeconds, 0f, DurationSeconds);

        public bool IsDone(float elapsedSeconds) =>
            elapsedSeconds >= DurationSeconds;
    }
}
