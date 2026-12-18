using UnityEngine;

namespace Features.GrappleModule {
    // Where the walk keys lead while they are held: the directions are taken from the screen (RockWalkDirection) when the
    // first key goes down, then go along with the surface round the rock and turn with the view, so holding a key walks
    // all the way round even where the level view looks away from the surface.
    public sealed class RockWalkFrame {
        private Vector3 _forward;
        private Vector3 _right;
        private Vector3 _viewFlat;
        private bool _isHeld;

        // The walk along the surface for this stick, as long as the stick (at most one).
        public Vector3 Read(Vector2 stick, Vector3 viewForward, Vector3 viewRight, Vector3 normal) {
            if (stick.sqrMagnitude < 0.0001f) {
                _isHeld = false;
                return Vector3.zero;
            }

            // The view's right stays level whatever its pitch, so its turn is the look's yaw alone.
            Vector3 viewFlat = Vector3.ProjectOnPlane(viewRight, Vector3.up);
            if (_isHeld == false) {
                _forward = RockWalkDirection.From(Vector2.up, viewForward, viewRight, normal);
                _right = RockWalkDirection.From(Vector2.right, viewForward, viewRight, normal);
                _isHeld = true;
            } else {
                Quaternion turn = Quaternion.AngleAxis(Vector3.SignedAngle(_viewFlat, viewFlat, Vector3.up), Vector3.up);
                _forward = Along(turn * _forward, _forward, normal);
                _right = Along(turn * _right, _right, normal);
            }

            _viewFlat = viewFlat;
            return (_forward * stick.y + _right * stick.x).normalized * Mathf.Min(stick.magnitude, 1f);
        }

        // The body stepped round the rock: the directions stay along its surface.
        public void Turn(Quaternion surfaceTurn) {
            _forward = surfaceTurn * _forward;
            _right = surfaceTurn * _right;
        }

        private static Vector3 Along(Vector3 direction, Vector3 before, Vector3 normal) {
            Vector3 along = Vector3.ProjectOnPlane(direction, normal);
            return along.sqrMagnitude > 0.0001f ? along.normalized : Vector3.ProjectOnPlane(before, normal).normalized;
        }
    }
}
