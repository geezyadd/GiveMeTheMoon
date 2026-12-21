using UnityEngine;

namespace Features.CharacterMovableModule.Scripts.Landing {
    // A thrown body's arc onto a floor: an even acceleration takes it from where it is, at the speed it has, to the touch
    // point in the seconds left, like a jump. Nothing stops or turns sharply on the way.
    public readonly struct FloorThrow {
        // This close to the touchdown the body just flies on: a small miss would ask for a huge push.
        private const float LastPushSeconds = 0.06f;
        // A body held up on the way is not shot off to catch up: no push is stronger than this, metres per second squared.
        private const float MaxPush = 120f;

        public readonly Vector3 Touch;
        public readonly float Seconds;

        public FloorThrow(Vector3 touch, float seconds) {
            Touch = touch;
            Seconds = seconds;
        }

        public Vector3 Acceleration(Vector3 position, Vector3 velocity, float secondsLeft) =>
            secondsLeft > LastPushSeconds
                ? Vector3.ClampMagnitude(
                    2f * (Touch - position - velocity * secondsLeft) / (secondsLeft * secondsLeft), MaxPush)
                : Vector3.zero;

        // Where the body is so many seconds after it was thrown.
        public Vector3 PointAfter(Vector3 position, Vector3 velocity, float seconds) =>
            position + velocity * seconds + Acceleration(position, velocity, Seconds) * (0.5f * seconds * seconds);
    }
}
