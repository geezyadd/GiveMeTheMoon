using NUnit.Framework;

namespace Features.OxygenModule.Editor.Tests {
    public sealed class AirLossRuleTests {
        [TestCase(1f, 0f)]
        [TestCase(0.3f, 0f)]
        [TestCase(0.2999f, 0.4f)]
        [TestCase(0.15f, 0.7f)]
        [TestCase(0f, 1f)]
        public void WhenTheAirIsLow_ThenTheEdgesAreSeenAtOnceAndCloseIn(float share, float edges) =>
            Assert.AreEqual(edges, Scripts.AirLossRule.Edges(share, 0.3f, 0.4f), 0.001f);

        [TestCase(0f, 0f)]
        [TestCase(0.4f, 0.25f)]
        [TestCase(0.7f, 0.625f)]
        [TestCase(1f, 1f)]
        public void WhenTheEdgesCloseIn_ThenTheHeartGetsLouder(float edges, float volume) =>
            Assert.AreEqual(volume, Scripts.AirLossRule.HeartVolume(edges, 0.4f, 0.25f), 0.001f);

        [TestCase(0f, false, 0f)]
        [TestCase(1.5f, false, 0.2f)]
        [TestCase(9f, false, 0.4f)]
        [TestCase(0f, true, 1f)]
        public void WhenThereIsNoAirLeft_ThenTheViewFadesOverTheGrace(float noAirSeconds, bool isDead, float blackout) =>
            Assert.AreEqual(blackout, Scripts.AirLossRule.Blackout(noAirSeconds, 3f, 0.4f, isDead), 0.001f);

        [TestCase(0f, 0.3f)]
        [TestCase(7.5f, 0.55f)]
        [TestCase(20f, 0.8f)]
        public void WhenFainted_ThenTheViewDarkensTowardTheEndButNotToBlack(float seconds, float blackout) =>
            Assert.AreEqual(blackout, Scripts.AirLossRule.FaintBlackout(seconds, 15f, 0.3f, 0.8f), 0.001f);
    }
}
