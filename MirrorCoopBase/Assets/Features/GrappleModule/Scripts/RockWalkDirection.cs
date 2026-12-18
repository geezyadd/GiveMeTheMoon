using UnityEngine;

namespace Features.GrappleModule {
    // Where the walk keys lead on a rock's surface, as the player sees it on a level view: forward goes the way the view
    // looks along the surface (up the screen when it looks straight at it), right goes right on the screen, under a rock
    // too. Where a screen direction has no share along the surface, the body's own side is taken.
    public static class RockWalkDirection {
        private const float MIN_LENGTH = 0.05f;
        // How much of the body's own right goes into the screen's right, so there is always some right to walk.
        private const float BODY_RIGHT_SHARE = 0.3f;

        // Along the surface, as long as the stick (at most one).
        public static Vector3 From(Vector2 stick, Vector3 viewForward, Vector3 viewRight, Vector3 normal) {
            if (stick.sqrMagnitude < 0.0001f)
                return Vector3.zero;

            Vector3 viewUp = Vector3.Cross(viewForward, viewRight);
            float lookingAt = Mathf.Max(-Vector3.Dot(viewForward, normal), 0f);
            Vector3 forward = Vector3.ProjectOnPlane(viewForward + viewUp * lookingAt, normal);
            if (forward.magnitude < MIN_LENGTH)
                forward = Vector3.ProjectOnPlane(viewUp, normal);
            forward.Normalize();

            Vector3 right = Vector3.ProjectOnPlane(viewRight, normal) + Vector3.Cross(normal, forward) * BODY_RIGHT_SHARE;
            right.Normalize();
            Vector3 direction = forward * stick.y + right * stick.x;
            return direction.normalized * Mathf.Min(stick.magnitude, 1f);
        }
    }
}
