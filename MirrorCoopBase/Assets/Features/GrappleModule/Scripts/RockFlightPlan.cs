using Features.PlayerAnimationModule;

namespace Features.GrappleModule {
    // What a flight to a rock shows, decided once when it begins, from its hook, so every peer decides the same: whether it
    // ends with a somersault, whether it shows a flight pose first, and how long before the rock the one goes over into the
    // other. A flight too short for both shows only the somersault.
    public sealed class RockFlightPlan {
        // The two chances are drawn apart.
        private const int SomersaultSalt = 0x2F0B4C47;

        private double _pullTime = double.NaN;

        public bool HasSomersault { get; private set; }
        public bool HasPose { get; private set; }
        // How long before the rock the somersault begins.
        public float SomersaultSeconds { get; private set; }

        // secondsLeft: to the rock, 0 while the rope does not pull yet.
        public void Step(double pullTime, float secondsLeft, GrappleConfiguration configuration, float poseChance) {
            if (secondsLeft <= 0f || IsFor(pullTime))
                return;

            _pullTime = pullTime;
            int seed = pullTime.GetHashCode();
            HasSomersault = secondsLeft >= configuration.RockFlipMinSeconds
                            && FlightPosePick.IsShown(seed ^ SomersaultSalt, configuration.RockFlipChance);
            float poseNeeds = HasSomersault ? configuration.RockFlipAfterPoseSeconds + configuration.PoseBeforeRockFlipSeconds : 0f;
            HasPose = secondsLeft >= poseNeeds && FlightPosePick.IsShown(seed, poseChance);
            SomersaultSeconds = HasPose ? configuration.RockFlipAfterPoseSeconds : configuration.RockFlipSeconds;
        }

        // The hook it was decided for.
        public bool IsFor(double pullTime) =>
            pullTime.Equals(_pullTime);
    }
}
