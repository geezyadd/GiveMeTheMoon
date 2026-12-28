using Features.PlayerAnimationModule;

namespace Features.GrappleModule {
    // What a flight to a rock shows, decided once when it begins, from its hook, so every peer decides the same: a flight
    // pose and then a plain landing, or a somersault at its end; never both, they would get in each other's way.
    public sealed class RockFlightPlan {
        // The two picks are drawn apart.
        private const int EitherSalt = 0x61C88647;

        private double _pullTime = double.NaN;

        public bool HasSomersault { get; private set; }
        public bool HasPose { get; private set; }

        // secondsLeft: to the rock, 0 while the rope does not pull yet. alwaysFlips: however short, and with no pose.
        public void Step(double pullTime, float secondsLeft, GrappleConfiguration configuration, float poseChance,
            bool alwaysFlips = false) {
            if (secondsLeft <= 0f || IsFor(pullTime))
                return;

            _pullTime = pullTime;
            if (alwaysFlips) {
                HasPose = false;
                HasSomersault = true;
                return;
            }

            int seed = pullTime.GetHashCode();
            HasPose = FlightPosePick.IsShown(seed, poseChance);
            if (secondsLeft < configuration.RockFlipMinSeconds) {
                HasSomersault = false;
                return;
            }

            HasPose = HasPose && FlightPosePick.IsShown(seed ^ EitherSalt, configuration.PoseInsteadOfRockFlipChance);
            HasSomersault = HasPose == false;
        }

        // The hook it was decided for.
        public bool IsFor(double pullTime) =>
            pullTime.Equals(_pullTime);
    }
}
