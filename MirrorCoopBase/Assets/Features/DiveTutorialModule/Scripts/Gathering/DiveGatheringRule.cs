namespace Features.DiveTutorialModule.Gathering {
    // When the gathering begins and when the crew is together: everyone on the platform at once, for a moment, so one
    // who only flies past does not count.
    public static class DiveGatheringRule {
        public static bool IsTogether(int onPlatform, int crew) =>
            crew > 0 && onPlatform >= crew;

        public static DiveGatheringPhase Next(DiveGatheringPhase phase, bool isAnyoneNear, float togetherSeconds,
                                              float secondsNeeded) =>
            phase switch {
                DiveGatheringPhase.Waiting when isAnyoneNear => DiveGatheringPhase.Gathering,
                DiveGatheringPhase.Gathering when togetherSeconds >= secondsNeeded => DiveGatheringPhase.Gathered,
                _ => phase
            };
    }
}
