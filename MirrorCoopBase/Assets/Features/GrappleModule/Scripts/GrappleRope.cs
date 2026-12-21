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

        // How fast the rope reels in, metres per second: a longer rope (how far it reaches) is a faster one, so the
        // farthest hook it makes reels in within Longest Reel Seconds. A rope with no limit has the plain speed.
        public float ReelSpeedOf(float reach) =>
            float.IsPositiveInfinity(reach)
                ? _configuration.ReelSpeed
                : Mathf.Max(_configuration.ReelSpeed, reach / _configuration.LongestReelSeconds);

        // The rope's length some time after it hooked: a far hook reels in to the reeled length at the reel speed,
        // a hook within the reeled length keeps its length.
        public float LengthAfter(float hookLength, double secondsSinceHook, float reelSpeed) {
            float reeled = Mathf.Min(hookLength, Mathf.Max(_configuration.ReeledLength, _configuration.MinLength));
            float reeledIn = hookLength - reelSpeed * (float)System.Math.Max(secondsSinceHook, 0d);
            return Mathf.Max(reeled, reeledIn);
        }

        // The rope of a heavy crystal: it reels in only down to the haul length, and one hooked nearer hangs loose until the
        // player is that far, so that the crystal is hauled behind the camera, not in front of it.
        public float HaulLengthAfter(float hookLength, double secondsSinceHook, float reelSpeed) =>
            Mathf.Max(_configuration.HaulLength,
                hookLength - reelSpeed * (float)System.Math.Max(secondsSinceHook, 0d));

        // How long a body takes to the hook: at the reel's speed, which it gets up to right after the hook, or at its own
        // when it already flies in faster (a plant's fling).
        public static float FlightSeconds(float distance, float closingSpeed, float reelSpeed) {
            float speed = Mathf.Max(closingSpeed, reelSpeed);
            return speed > 0f ? distance / speed : 0f;
        }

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
