using UnityEngine;

namespace Features.GrappleModule {
    // The rope's pull: a one-sided spring that only pulls when stretched past its length, damped by how fast it
    // stretches. Worked out on the pair's reduced mass, so a light rock and a heavy one feel the same to tune and
    // each side gets the same force: the lighter one moves more.
    public sealed class GrappleRope {
        private readonly GrappleConfiguration _configuration;

        public GrappleRope(GrappleConfiguration configuration) =>
            _configuration = configuration;

        // The rope's length when hooked at this distance.
        public float LengthAt(float distance) =>
            Mathf.Max(distance, _configuration.MinLength);

        // A fixed point (no mass) leaves the whole pull to the player.
        public static float ReducedMass(float playerMass, float targetMass) =>
            targetMass <= 0f ? playerMass : playerMass * targetMass / (playerMass + targetMass);

        // The pull in newtons along the rope; 0 while it is slack.
        public float Tension(float distance, float stretchSpeed, float length, float reducedMass) {
            float stretch = distance - length;
            if (stretch <= 0f)
                return 0f;

            float acceleration = _configuration.Stiffness * stretch + _configuration.Damping * stretchSpeed;
            return reducedMass * Mathf.Clamp(acceleration, 0f, _configuration.MaxAcceleration);
        }
    }
}
