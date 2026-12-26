using UnityEngine;

namespace Features.CameraModule.Scripts {
    // Collects the look input until it is taken. The input system adds up the mouse's movement within a frame by itself:
    // every event of a frame brings the whole movement of that frame so far, not a part of it. So only what is new since
    // the frame's last event is added; adding every event would count the first ones twice and jerk the view.
    public sealed class LookInput {
        private Vector2 _pending;
        private Vector2 _shownThisFrame;
        private int _frame = -1;

        public void Add(Vector2 movementOfFrame, int frame) {
            if (frame != _frame) {
                _frame = frame;
                _shownThisFrame = Vector2.zero;
            }

            _pending += movementOfFrame - _shownThisFrame;
            _shownThisFrame = movementOfFrame;
        }

        public Vector2 Take() {
            Vector2 taken = _pending;
            _pending = Vector2.zero;
            return taken;
        }

        public void Drop() =>
            _pending = Vector2.zero;
    }
}
