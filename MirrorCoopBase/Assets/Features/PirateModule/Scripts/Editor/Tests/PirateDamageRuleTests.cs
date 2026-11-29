using Features.PirateModule.Core;
using NUnit.Framework;

namespace Features.PirateModule.Editor.Tests {
    public sealed class PirateDamageRuleTests {
        private readonly PirateDamageRule _rule = new();

        [Test]
        public void ApplyDamage_TakesTheDamageOff() =>
            Assert.That(_rule.ApplyDamage(100f, 30f), Is.EqualTo(70f));

        [Test]
        public void ApplyDamage_NeverGoesBelowZero() =>
            Assert.That(_rule.ApplyDamage(20f, 50f), Is.EqualTo(0f));

        [Test]
        public void ApplyDamage_NoHealthLeft_StaysAtZero() =>
            Assert.That(_rule.ApplyDamage(0f, 10f), Is.EqualTo(0f));

        [Test]
        public void ApplyDamage_NoDamage_ChangesNothing() =>
            Assert.That(_rule.ApplyDamage(80f, 0f), Is.EqualTo(80f));

        [Test]
        public void ExplosionDamage_FullAtAndAboveTheFullDamageSpeed() {
            Assert.That(_rule.ExplosionDamage(20f, 20f, 60f), Is.EqualTo(60f));
            Assert.That(_rule.ExplosionDamage(32f, 20f, 60f), Is.EqualTo(60f));
        }

        [Test]
        public void ExplosionDamage_SlowerWave_DoesLessInProportion() =>
            Assert.That(_rule.ExplosionDamage(10f, 20f, 60f), Is.EqualTo(30f).Within(0.001f));

        [Test]
        public void ExplosionDamage_NoWave_DoesNothing() =>
            Assert.That(_rule.ExplosionDamage(0f, 20f, 60f), Is.EqualTo(0f));
    }
}
