using System;

namespace Features.CameraModule.Scripts.Models {
    public sealed class CursorModel {
        private const string UNMATCHED_RELEASE_MESSAGE = "ReleaseFreeCursor called without a matching RequestFreeCursor.";

        private int _freeCursorRequests;

        public bool IsFreeCursorRequested => _freeCursorRequests > 0;

        public event Action OnFreeCursorRequestedChanged;

        public void RequestFreeCursor() {
            _freeCursorRequests++;
            if (_freeCursorRequests == 1)
                OnFreeCursorRequestedChanged?.Invoke();
        }

        public void ReleaseFreeCursor() {
            if (_freeCursorRequests == 0)
                throw new InvalidOperationException(UNMATCHED_RELEASE_MESSAGE);

            _freeCursorRequests--;
            if (_freeCursorRequests == 0)
                OnFreeCursorRequestedChanged?.Invoke();
        }
    }
}
