using UnityEngine;

namespace Features.PlaneModule {
    // How far ahead of the nose the pilot has pulled the view over the top or under the bottom. The view turns faster than the
    // plane: more than half a turn ahead, the shortest way to it would be back, so the plane goes on the way it was pulled.
    public sealed class PlaneLoopLead {
        private const float FULL_TURN = 360f;
        // Closer than this the shortest way is the right one.
        private const float FROM_DEGREES = 90f;
        // The turn is a loop, not a turn to the side, while its axis is this square to the view's up.
        private const float MOST_AXIS_ALONG_UP = 0.5f;

        private Vector3 _lastDirection;
        private float _degrees;

        public bool IsAhead { get; private set; }
        public Vector3 Axis { get; private set; }

        // Before the plane turns this step.
        public void Follow(Vector3 forward, Vector3 wantedDirection, Vector3 wantedUp) {
            if (IsAhead)
                Advance(wantedDirection);
            else
                Begin(forward, wantedDirection, wantedUp);

            _lastDirection = wantedDirection;
        }

        public void Turned(float degrees) =>
            _degrees -= degrees;

        private void Begin(Vector3 forward, Vector3 wantedDirection, Vector3 wantedUp) {
            float degrees = Vector3.Angle(forward, wantedDirection);
            Vector3 axis = Vector3.Cross(forward, wantedDirection).normalized;
            if (degrees < FROM_DEGREES || axis == Vector3.zero || Mathf.Abs(Vector3.Dot(axis, wantedUp)) > MOST_AXIS_ALONG_UP)
                return;

            IsAhead = true;
            Axis = axis;
            _degrees = degrees;
        }

        private void Advance(Vector3 wantedDirection) {
            _degrees += Vector3.SignedAngle(Vector3.ProjectOnPlane(_lastDirection, Axis), Vector3.ProjectOnPlane(wantedDirection, Axis), Axis);
            // However fast the mouse went, one loop is owed at most.
            if (_degrees > FULL_TURN)
                _degrees -= FULL_TURN;

            IsAhead = _degrees >= FROM_DEGREES;
        }
    }
}
