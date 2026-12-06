using Features.WatcherModule.Core;
using NUnit.Framework;

namespace Features.WatcherModule.Editor.Tests {
    public sealed class WatcherDamageRuleTests {
        // The shipped health and a pistol shot (WeaponModule's Pistol: 12 a hit).
        private const float HEALTH = 48f;
        private const float PISTOL = 12f;

        private WatcherDamageRule _rule;

        [SetUp]
        public void SetUp() =>
            _rule = new WatcherDamageRule();

        [Test]
        public void ApplyDamage_OneShotDoesNotKill() =>
            Assert.That(_rule.ApplyDamage(HEALTH, PISTOL), Is.GreaterThan(0f));

        [Test]
        public void ApplyDamage_SeveralShotsKill() {
            float health = HEALTH;
            int shots = 0;
            while (health > 0f && shots < 100) {
                health = _rule.ApplyDamage(health, PISTOL);
                shots++;
            }

            Assert.That(shots, Is.EqualTo(4));
        }

        [Test]
        public void ApplyDamage_NeverBelowZero() =>
            Assert.That(_rule.ApplyDamage(5f, 50f), Is.EqualTo(0f));

        [Test]
        public void ApplyDamage_NegativeDamageDoesNothing() =>
            Assert.That(_rule.ApplyDamage(10f, -5f), Is.EqualTo(10f));
    }
}
