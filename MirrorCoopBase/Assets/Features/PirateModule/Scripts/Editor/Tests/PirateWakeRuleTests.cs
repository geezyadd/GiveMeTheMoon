using Features.PirateModule.Core;
using NUnit.Framework;

namespace Features.PirateModule.Editor.Tests {
    // The pirates wake within the wake distance, stay between the two and sleep past the sleep distance.
    public sealed class PirateWakeRuleTests {
        private const float WAKE = 250f;
        private const float SLEEP = 350f;

        [TestCase(false, 249f, true)]
        [TestCase(false, 300f, false)]
        [TestCase(true, 300f, true)]
        [TestCase(true, 351f, false)]
        public void ThePiratesAreThereByTheNearestOne(bool isAwake, float distance, bool expected) =>
            Assert.AreEqual(expected, PirateWakeRule.ShouldBeAwake(isAwake, distance * distance, WAKE, SLEEP));

        [Test]
        public void WithNobodyAroundTheySleep() =>
            Assert.IsFalse(PirateWakeRule.ShouldBeAwake(true, float.PositiveInfinity, WAKE, SLEEP));
    }
}
