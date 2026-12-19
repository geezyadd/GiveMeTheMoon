using Features.ExplosionModule.Darkness;
using NUnit.Framework;

namespace Features.ExplosionModule.Editor.Tests {
    public sealed class ExplosionDarknessRuleTests {
        private const float HOLD = 1f;
        private const float FADE = 3f;

        [Test]
        public void WhenTheBlastGoesOff_ThenItIsFullyDarkWhiteAndLit() {
            Assert.AreEqual(1f, ExplosionDarknessRule.Weight(0f, HOLD, FADE), 0.0001f);
            Assert.AreEqual(1f, ExplosionDarknessRule.White(0f, 0.2f), 0.0001f);
            Assert.AreEqual(1f, ExplosionDarknessRule.Light(0f, HOLD, FADE), 0.0001f);
        }

        [Test]
        public void WhenTheHoldIsOver_ThenTheDarkFades() {
            Assert.AreEqual(1f, ExplosionDarknessRule.Weight(HOLD, HOLD, FADE), 0.0001f);
            Assert.AreEqual(0.5f, ExplosionDarknessRule.Weight(HOLD + FADE * 0.5f, HOLD, FADE), 0.0001f);
        }

        [Test]
        public void WhenItIsOver_ThenNothingIsLeft() {
            Assert.AreEqual(0f, ExplosionDarknessRule.Weight(HOLD + FADE, HOLD, FADE), 0.0001f);
            Assert.AreEqual(0f, ExplosionDarknessRule.Light(HOLD + FADE, HOLD, FADE), 0.0001f);
            Assert.AreEqual(0f, ExplosionDarknessRule.White(0.2f, 0.2f), 0.0001f);
        }
    }
}
