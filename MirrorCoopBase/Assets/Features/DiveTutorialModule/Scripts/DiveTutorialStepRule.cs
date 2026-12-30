namespace Features.DiveTutorialModule {
    // The step follows what the player does, not a fixed order: one who falls off or skips ahead is told what fits. The
    // button is told only with the crosshair on a rock; until then, to aim.
    public static class DiveTutorialStepRule {
        public static DiveTutorialStep Select(DiveTutorialSituation situation, float clickOnlySeconds) {
            if (situation.IsStanding)
                return DiveTutorialStep.Walk;

            if (situation.IsFlyingToStand)
                return DiveTutorialStep.None;

            bool isHooked = situation.HookedSeconds >= 0f;
            if (isHooked && situation.IsNearRock == false && situation.HookedSeconds < clickOnlySeconds)
                return DiveTutorialStep.None;

            if (situation.IsAimedAtRock == false)
                return DiveTutorialStep.Aim;

            if (situation.IsNearRock)
                return DiveTutorialStep.HoldToStand;

            return isHooked ? DiveTutorialStep.HoldToFly : DiveTutorialStep.Hook;
        }
    }
}
