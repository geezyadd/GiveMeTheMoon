using UnityEngine;

namespace Features.GrappleModule {
    // Where the walk keys lead on a rock's surface, as the player sees it on a level view: forward goes the way the view
    // looks along the surface (up the screen when it looks straight at it), right goes right on the screen, under a rock
    // too. Where a screen direction has no share along the surface, the body's own side is taken.
    public readonly struct RockWalkDirection {
        private const float MIN_LENGTH = 0.05f;
        // How much of the body's own right goes into the screen's right, so there is always some right to walk.
        private const float BODY_RIGHT_SHARE = 0.3f;
        // The length a screen direction has along the surface: under the first it says nothing (a small step swings it
        // round), from the second on it is clear.
        private const float UNCLEAR_LENGTH = 0.5f;
        private const float CLEAR_LENGTH = 0.9f;

        public readonly Vector3 Forward;
        public readonly Vector3 Right;
        // How far the screen's direction can be trusted here, 0 to 1.
        public readonly float ForwardClarity;
        public readonly float RightClarity;

        private RockWalkDirection(Vector3 forward, Vector3 right) {
            Forward = forward.normalized;
            Right = right.normalized;
            ForwardClarity = Mathf.InverseLerp(UNCLEAR_LENGTH, CLEAR_LENGTH, forward.magnitude);
            // The right leans on the forward.
            RightClarity = ForwardClarity * Mathf.InverseLerp(UNCLEAR_LENGTH, CLEAR_LENGTH, right.magnitude);
        }

        public static RockWalkDirection On(Vector3 viewForward, Vector3 viewRight, Vector3 normal) {
            Vector3 viewUp = Vector3.Cross(viewForward, viewRight);
            float lookingAt = Mathf.Max(-Vector3.Dot(viewForward, normal), 0f);
            Vector3 forward = Vector3.ProjectOnPlane(viewForward + viewUp * lookingAt, normal);
            Vector3 side = forward.magnitude < MIN_LENGTH ? Vector3.ProjectOnPlane(viewUp, normal) : forward;
            Vector3 right = Vector3.ProjectOnPlane(viewRight, normal)
                            + Vector3.Cross(normal, side.normalized) * BODY_RIGHT_SHARE;
            return forward.magnitude < MIN_LENGTH
                ? new RockWalkDirection(side.normalized * MIN_LENGTH, right)
                : new RockWalkDirection(forward, right);
        }

        // Along the surface, as long as the stick (at most one).
        public static Vector3 From(Vector2 stick, Vector3 viewForward, Vector3 viewRight, Vector3 normal) {
            RockWalkDirection screen = On(viewForward, viewRight, normal);
            Vector3 direction = screen.Forward * stick.y + screen.Right * stick.x;
            return direction.normalized * Mathf.Min(stick.magnitude, 1f);
        }
    }
}
