using NUnit.Framework;

namespace Features.DiveTutorialModule.Editor.Tests {
    public sealed class DiveTutorialStepRuleTests {
        private const float CLICK_ONLY_SECONDS = 0.7f;
        private const float NOT_HOOKED = -1f;

        // Standing, flying to stand, near a rock, aimed at it, seconds on the rope.
        [TestCase(false, false, false, false, NOT_HOOKED, DiveTutorialStep.Aim)]
        [TestCase(false, false, false, true, NOT_HOOKED, DiveTutorialStep.Hook)]
        [TestCase(false, false, false, true, 0.2f, DiveTutorialStep.None)]
        [TestCase(false, false, false, true, 1f, DiveTutorialStep.HoldToFly)]
        [TestCase(false, false, false, false, 1f, DiveTutorialStep.Aim)]
        [TestCase(false, true, false, true, 1f, DiveTutorialStep.None)]
        [TestCase(false, true, true, false, 2f, DiveTutorialStep.None)]
        [TestCase(false, false, true, true, 3f, DiveTutorialStep.HoldToStand)]
        [TestCase(false, false, true, false, 3f, DiveTutorialStep.Aim)]
        [TestCase(false, false, true, true, NOT_HOOKED, DiveTutorialStep.HoldToStand)]
        [TestCase(true, true, true, false, 3f, DiveTutorialStep.Walk)]
        public void StepFitsWhatThePlayerDoes(bool isStanding, bool isFlyingToStand, bool isNearRock, bool isAimedAtRock,
                                              float hookedSeconds, DiveTutorialStep expected) {
            var situation = new DiveTutorialSituation(isStanding, isFlyingToStand, isNearRock, isAimedAtRock, hookedSeconds);

            Assert.AreEqual(expected, DiveTutorialStepRule.Select(situation, CLICK_ONLY_SECONDS));
        }
    }
}
