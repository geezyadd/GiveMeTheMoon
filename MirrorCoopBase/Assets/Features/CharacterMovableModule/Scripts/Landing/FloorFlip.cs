using UnityEngine;

namespace Features.CharacterMovableModule.Scripts.Landing {
    // The flight of a somersault onto a floor: it lasts a set time, from which the pose is turned (Share), and brings the
    // weightless body down to its standing height right at the end, slower and slower.
    public sealed class FloorFlip {
        // The body comes down this much faster at the start than on average, and softly at the end.
        private const float FrontLoad = 1.5f;

        private float _seconds;
        private float _elapsed;
        private float _touchHeight;

        public float Share => _seconds > 0f ? Mathf.Clamp01(_elapsed / _seconds) : 1f;
        public float SecondsLeft => Mathf.Max(_seconds - _elapsed, 0f);
        public float TouchHeight => _touchHeight;
        public bool IsOver => _elapsed >= _seconds;

        // How long a somersault to a touchdown that far at that speed takes.
        public static float SecondsTo(float distance, float speed, float minSeconds, float maxSeconds) =>
            Mathf.Clamp(FrontLoad * distance / Mathf.Max(speed, 0.01f), minSeconds, maxSeconds);

        // At this limit of the fall it gets down by the drop before it is over.
        public static bool CanReach(float drop, float seconds, float maxFallSpeed) =>
            drop <= maxFallSpeed * seconds;

        public void Begin(float seconds, float touchHeight) {
            _seconds = seconds;
            _elapsed = 0f;
            _touchHeight = touchHeight;
        }

        // The floor behind the edge is higher than the one it was to come down on. Never lowered.
        public void RaiseTo(float touchHeight) =>
            _touchHeight = Mathf.Max(_touchHeight, touchHeight);

        public void Tick(float deltaTime) =>
            _elapsed += deltaTime;

        // The vertical speed that brings a body at this height down to the touch height by the end.
        public float VerticalSpeed(float height, float maxSpeed) {
            float left = Mathf.Max(_seconds - _elapsed, 0.02f);
            return Mathf.Clamp(FrontLoad * (_touchHeight - height) / left, -maxSpeed, maxSpeed);
        }
    }
}
