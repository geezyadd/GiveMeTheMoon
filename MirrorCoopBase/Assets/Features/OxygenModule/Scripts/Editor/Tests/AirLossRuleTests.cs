using NUnit.Framework;

namespace Features.OxygenModule.Editor.Tests {
    public sealed class AirLossRuleTests {
        [TestCase(30f, 0f)]
        [TestCase(10f, 0f)]
        [TestCase(5f, 0.5f)]
        [TestCase(0f, 1f)]
        public void WhenTheAirRunsOut_ThenTheEdgesCloseInOverTheLastSeconds(float oxygen, float edges) =>
            Assert.AreEqual(edges, Scripts.AirLossRule.Edges(oxygen, 10f), 0.001f);

        [TestCase(5f, 0.2f, false, 0f)]
        [TestCase(0f, 1f, false, 0f)]
        [TestCase(0f, 0.5f, false, 0.2f)]
        [TestCase(0f, 0f, true, 1f)]
        [TestCase(30f, 1f, true, 1f)]
        public void WhenThereIsNoAirLeft_ThenTheViewFadesWithTheHealth(float oxygen, float health, bool isDead, float blackout) =>
            Assert.AreEqual(blackout, Scripts.AirLossRule.Blackout(oxygen, health, 0.4f, isDead), 0.001f);
    }
}
