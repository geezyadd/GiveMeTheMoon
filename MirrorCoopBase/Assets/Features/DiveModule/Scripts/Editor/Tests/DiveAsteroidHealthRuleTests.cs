using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveAsteroidHealthRuleTests {
        [Test]
        public void WhenAsteroidIsBigger_ThenItHasMoreHealth() =>
            Assert.Greater(DiveAsteroidHealthRule.MaxHealth(6f, 30f), DiveAsteroidHealthRule.MaxHealth(1f, 30f));

        [Test]
        public void WhenHitHarderThanItsHealth_ThenNothingIsLeft() =>
            Assert.AreEqual(0f, DiveAsteroidHealthRule.AfterHit(5f, 12f));

        [Test]
        public void WhenHitWithNegativeDamage_ThenHealthStays() =>
            Assert.AreEqual(5f, DiveAsteroidHealthRule.AfterHit(5f, -3f));

        [Test]
        public void WhenWhole_ThenNotTinted() =>
            Assert.AreEqual(Color.white, DiveAsteroidHealthRule.Tint(DiveAsteroidHealthRule.Damage(30f, 30f), Color.black));

        [Test]
        public void WhenHalfBroken_ThenHalfwayToBrokenTint() {
            Color tint = DiveAsteroidHealthRule.Tint(DiveAsteroidHealthRule.Damage(15f, 30f), Color.black);
            Assert.AreEqual(0.5f, tint.r, 0.001f);
        }
    }
}
