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
    }
}
