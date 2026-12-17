using UnityEngine;

namespace Features.GrappleModule {
    // The hold of a body whose feet are planted on a rock: a damped spring toward its standing spot, the damping on the
    // speed off the planted point's own speed (so the body rides a drifting rock), capped.
    public static class GrapplePlantSpring {
        public static Vector3 Acceleration(Vector3 position, Vector3 velocity, Vector3 spot, Vector3 spotVelocity,
            float stiffness, float damping, float maxAcceleration) {
            Vector3 pull = (spot - position) * stiffness + (spotVelocity - velocity) * damping;
            return Vector3.ClampMagnitude(pull, maxAcceleration);
        }

        // The hold while the body is still flying in to its spot: the same spring, but the damping takes only the
        // sideways speed, so the body keeps its speed toward the rock (the approach brake alone caps it) and lands hard.
        public static Vector3 Landing(Vector3 position, Vector3 velocity, Vector3 spot, Vector3 spotVelocity,
            float stiffness, float damping, float maxAcceleration) {
            Vector3 toSpot = spot - position;
            Vector3 relative = velocity - spotVelocity;
            Vector3 sideways = toSpot.sqrMagnitude > 0.000001f
                ? Vector3.ProjectOnPlane(relative, toSpot.normalized)
                : relative;
            Vector3 pull = toSpot * stiffness - sideways * damping;
            return Vector3.ClampMagnitude(pull, maxAcceleration);
        }

        // The approach brake on top of the hold: a body flying in faster than it could still stop from (its closing speed
        // over sqrt(endSpeed² + 2 · braking · distance)) is slowed down to that speed within this step, at most by
        // maxBrake, so it reaches its spot at about the end speed instead of slamming into the rock.
        public static Vector3 Brake(Vector3 position, Vector3 velocity, Vector3 spot, Vector3 spotVelocity,
            Vector3 acceleration, float braking, float endSpeed, float maxBrake, float deltaTime) {
            Vector3 toSpot = spot - position;
            float distance = toSpot.magnitude;
            if (distance <= 0.0001f || deltaTime <= 0f)
                return acceleration;

            Vector3 direction = toSpot / distance;
            float closing = Vector3.Dot(velocity - spotVelocity + acceleration * deltaTime, direction);
            float allowed = StopSpeed(distance, braking, endSpeed);
            if (closing <= allowed)
                return acceleration;

            float slowDown = Mathf.Min((closing - allowed) / deltaTime, maxBrake);
            return acceleration - direction * slowDown;
        }

        // The fastest a body may close in from this far and still slow down to the end speed at its spot.
        public static float StopSpeed(float distance, float braking, float endSpeed) =>
            Mathf.Sqrt(endSpeed * endSpeed + 2f * Mathf.Max(braking, 0f) * Mathf.Max(distance, 0f));
    }
}
