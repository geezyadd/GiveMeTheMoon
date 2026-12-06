using UnityEngine;

namespace Features.WatcherModule.Core {
    // One smooth flight step. The velocity turns toward the target at a limited rate and its speed changes at a
    // limited acceleration, so a new target bends the course instead of snapping it; it slows down near a goal (not
    // near a point on the way) and while it still has to turn far. Far from the target the course weaves gently from
    // side to side (a sine on the weave phase), fading out before a stop. The body turns to its course (or a given
    // facing) exponentially, pitch limited, and banks into the turn it still has to make.
    public sealed class WatcherFlightRule : IWatcherFlightRule {
        // Slower than this it turns freely: a hover's small corrections need no curve.
        private const float FREE_TURN_SPEED = 1.5f;
        // Facing the opposite way it keeps this share of its speed while it turns.
        private const float TURN_SPEED_SHARE = 0.35f;
        // Onto a goal it never flies faster than it can brake at this share of its acceleration, so it does not overshoot.
        private const float BRAKE_SHARE = 0.5f;
        // The weave's up and down part, as a share of its side to side part, and its slower beat.
        private const float WEAVE_VERTICAL_SHARE = 0.3f;
        private const float WEAVE_VERTICAL_BEAT = 0.7f;
        private const float EPSILON = 0.0001f;

        public Vector3 Steer(Vector3 velocity, Vector3 toTarget, bool isGoal, float weavePhase, in WatcherSteeringLimits limits, float deltaTime) {
            float distance = toTarget.magnitude;
            if (distance < EPSILON)
                return Vector3.MoveTowards(velocity, Vector3.zero, limits.Acceleration * deltaTime);

            Vector3 desiredDirection = Weave(toTarget / distance, distance, weavePhase, limits);
            float desiredSpeed = isGoal ? ArrivalSpeed(distance, limits) : limits.MaxSpeed;
            float speed = velocity.magnitude;
            Vector3 currentDirection = speed > EPSILON ? velocity / speed : desiredDirection;
            Vector3 direction = speed < FREE_TURN_SPEED
                ? desiredDirection
                : Vector3.RotateTowards(currentDirection, desiredDirection, limits.TurnRateRadians * deltaTime, 0f);
            float alignment = Mathf.Clamp01(Vector3.Dot(currentDirection, desiredDirection));
            float targetSpeed = desiredSpeed * Mathf.Lerp(TURN_SPEED_SHARE, 1f, alignment);
            return direction * Mathf.MoveTowards(speed, targetSpeed, limits.Acceleration * deltaTime);
        }

        public Quaternion Face(Quaternion current, Vector3 forward, in WatcherFacingLimits limits, float deltaTime) {
            Vector3 flat = new(forward.x, 0f, forward.z);
            if (flat.sqrMagnitude < EPSILON)
                return current;

            float pitch = Mathf.Clamp(Mathf.Atan2(forward.y, flat.magnitude) * Mathf.Rad2Deg, -limits.MaxPitchDegrees, limits.MaxPitchDegrees);
            Vector3 currentFlat = current * Vector3.forward;
            currentFlat.y = 0f;
            float turnLeft = currentFlat.sqrMagnitude > EPSILON ? Vector3.SignedAngle(currentFlat, flat, Vector3.up) : 0f;
            float bank = Mathf.Clamp(-turnLeft * limits.BankPerDegree, -limits.MaxBankDegrees, limits.MaxBankDegrees);
            Quaternion target = Quaternion.LookRotation(flat.normalized, Vector3.up) * Quaternion.Euler(-pitch, 0f, bank);
            return Quaternion.Slerp(current, target, 1f - Mathf.Exp(-limits.Sharpness * deltaTime));
        }

        // Slows down over the slow-down distance and keeps a speed it can still stop from in time.
        private static float ArrivalSpeed(float distance, in WatcherSteeringLimits limits) {
            float linear = limits.MaxSpeed * Mathf.Clamp01(distance / limits.SlowDownDistance);
            float braking = Mathf.Sqrt(2f * limits.Acceleration * BRAKE_SHARE * distance);
            return Mathf.Min(linear, braking);
        }

        private static Vector3 Weave(Vector3 direction, float distance, float phase, in WatcherSteeringLimits limits) {
            float fade = Mathf.Clamp01((distance - limits.SlowDownDistance) / limits.WeaveFadeDistance);
            float side = Mathf.Sin(phase) * limits.WeaveShare * fade;
            if (Mathf.Abs(side) < EPSILON)
                return direction;

            Vector3 sideways = Vector3.Cross(Vector3.up, direction);
            if (sideways.sqrMagnitude < EPSILON)
                sideways = Vector3.right;

            float vertical = Mathf.Cos(phase * WEAVE_VERTICAL_BEAT) * limits.WeaveShare * fade * WEAVE_VERTICAL_SHARE;
            return (direction + sideways.normalized * side + Vector3.up * vertical).normalized;
        }
    }
}
