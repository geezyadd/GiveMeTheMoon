using UnityEngine;

namespace Features.TelescopeModule.Core {
    // A locked observer's hold on the interact button to give up: it completes once after the hold time and starts
    // over the moment the button is let go, so a short press does nothing.
    public sealed class TelescopeGiveUpHold {
        private readonly float _seconds;

        private float _elapsed;
        private bool _isDone;

        public TelescopeGiveUpHold(float seconds) =>
            _seconds = seconds;

        // 0: not holding, up to 1: done.
        public float Progress =>
            _seconds > 0f ? Mathf.Clamp01(_elapsed / _seconds) : 1f;

        // True only on the step the hold completes.
        public bool Advance(bool isPressed, float deltaTime) {
            if (isPressed == false) {
                Reset();
                return false;
            }

            if (_isDone)
                return false;

            _elapsed += deltaTime;
            _isDone = _elapsed >= _seconds;
            return _isDone;
        }

        public void Reset() {
            _elapsed = 0f;
            _isDone = false;
        }
    }
}
