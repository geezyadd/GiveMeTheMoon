using UnityEngine;

namespace Features.GrappleModule {
    // Where the walk keys lead while they are held. A key takes its direction from the screen (RockWalkDirection) as it goes
    // down; then every step the direction goes along with the surface and the view's turn, and is drawn back to the
    // screen's, so a long walk gathers no error. Two things keep a held key going all the way round a rock: where the
    // screen says little (the view looks away from the surface) it is not drawn, and past that side, where the screen's
    // direction is turned round, it is drawn to the opposite one, not back the way it came.
    public sealed class RockWalkFrame {
        private const float MIN_STICK = 0.01f;

        private Vector3 _forward;
        private Vector3 _right;
        private Vector3 _viewFlat;
        private float _heldForward;
        private float _heldRight;

        // The walk along the surface for this stick, as long as the stick (at most one). screenShare: how much of the way
        // to the screen's direction is made up in this step, 0 to 1.
        public Vector3 Read(Vector2 stick, Vector3 viewForward, Vector3 viewRight, Vector3 normal, float screenShare) {
            RockWalkDirection screen = RockWalkDirection.On(viewForward, viewRight, normal);
            // The view's right stays level whatever its pitch, so its turn is the look's yaw alone.
            Vector3 viewFlat = Vector3.ProjectOnPlane(viewRight, Vector3.up);
            Quaternion viewTurn = Quaternion.AngleAxis(Vector3.SignedAngle(_viewFlat, viewFlat, Vector3.up), Vector3.up);
            _viewFlat = viewFlat;

            _forward = Follow(_forward, ref _heldForward, stick.y, screen.Forward, screen.ForwardClarity * screenShare,
                viewTurn, normal);
            _right = Follow(_right, ref _heldRight, stick.x, screen.Right, screen.RightClarity * screenShare, viewTurn, normal);
            return (_forward * stick.y + _right * stick.x).normalized * Mathf.Min(stick.magnitude, 1f);
        }

        // The body stepped round the rock: the directions stay along its surface.
        public void Turn(Quaternion surfaceTurn) {
            _forward = surfaceTurn * _forward;
            _right = surfaceTurn * _right;
        }

        private static Vector3 Follow(Vector3 direction, ref float held, float stick, Vector3 screen, float share,
            Quaternion viewTurn, Vector3 normal) {
            float pressed = Mathf.Abs(stick) < MIN_STICK ? 0f : Mathf.Sign(stick);
            bool isPressedAnew = pressed != held;
            held = pressed;
            if (pressed == 0f || isPressedAnew)
                return screen;

            Vector3 along = Along(viewTurn * direction, direction, normal);
            Vector3 nearest = Vector3.Dot(along, screen) >= 0f ? screen : -screen;
            return Vector3.Slerp(along, nearest, share).normalized;
        }

        private static Vector3 Along(Vector3 direction, Vector3 before, Vector3 normal) {
            Vector3 along = Vector3.ProjectOnPlane(direction, normal);
            return along.sqrMagnitude > 0.0001f ? along.normalized : Vector3.ProjectOnPlane(before, normal).normalized;
        }
    }
}
