using Features.DiveTutorialModule.Gathering;
using NUnit.Framework;

namespace Features.DiveTutorialModule.Editor.Tests {
    public sealed class DiveGatheringRuleTests {
        private const float NEEDED = 1f;

        [TestCase(2, 2, true)]
        [TestCase(1, 2, false)]
        [TestCase(1, 1, true)]
        [TestCase(0, 0, false)]
        public void CrewIsTogetherOnlyWhenEveryoneIsOnThePlatform(int onPlatform, int crew, bool expected) =>
            Assert.AreEqual(expected, DiveGatheringRule.IsTogether(onPlatform, crew));

        [TestCase(DiveGatheringPhase.Waiting, false, 0f, DiveGatheringPhase.Waiting)]
        [TestCase(DiveGatheringPhase.Waiting, true, 0f, DiveGatheringPhase.Gathering)]
        [TestCase(DiveGatheringPhase.Gathering, true, 0.5f, DiveGatheringPhase.Gathering)]
        [TestCase(DiveGatheringPhase.Gathering, false, 0f, DiveGatheringPhase.Gathering)]
        [TestCase(DiveGatheringPhase.Gathering, true, 1f, DiveGatheringPhase.Gathered)]
        [TestCase(DiveGatheringPhase.Gathered, true, 0f, DiveGatheringPhase.Gathered)]
        public void PhaseFollowsTheCrew(DiveGatheringPhase phase, bool isAnyoneNear, float togetherSeconds,
                                        DiveGatheringPhase expected) =>
            Assert.AreEqual(expected, DiveGatheringRule.Next(phase, isAnyoneNear, togetherSeconds, NEEDED));
    }
}
