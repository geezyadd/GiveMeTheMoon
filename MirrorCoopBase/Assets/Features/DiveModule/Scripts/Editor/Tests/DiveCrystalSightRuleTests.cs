using Features.DiveModule.Death;
using NUnit.Framework;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveCrystalSightRuleTests {
        private const float SIGHT = 100f;

        [TestCase(0f, 1f)]
        [TestCase(80f, 1f)]
        [TestCase(90f, 0.5f)]
        [TestCase(100f, 0f)]
        [TestCase(500f, 0f)]
        public void CrystalShrinksOverTheLastPartOfTheSight(float distance, float share) =>
            Assert.AreEqual(share, DiveCrystalSightRule.ShownShare(distance, SIGHT), 0.001f);
    }
}
