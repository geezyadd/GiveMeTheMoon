using UnityEngine;

namespace Features.PoiEyeModule.Core {
    // The owner's side of red: the local player's own circle. Its middle is where the player stands when their circle
    // first shows on this peer, so the check starts when this player sees red, whatever their ping. Moving farther than
    // the radius along the floor (height does not count) is reported once; a new circle starts again.
    public sealed class PoiEyeOwnCircle {
        private bool _hasCircle;
        private bool _isReported;
        private Vector2 _center;

        // True on the step the player left their circle.
        public bool Step(bool hasCircle, Vector2 floor, float radius) {
            if (hasCircle == false) {
                _hasCircle = false;
                _isReported = false;
                return false;
            }

            if (_hasCircle == false) {
                _hasCircle = true;
                _isReported = false;
                _center = floor;
                return false;
            }

            if (_isReported || Vector2.Distance(floor, _center) <= radius)
                return false;

            _isReported = true;
            return true;
        }
    }
}
