using Features.PirateModule.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.PirateModule.Editor.Tests {
    public sealed class PirateShootRuleTests {
        private const float RANGE = 30f;
        private const float SPREAD = 4f;
        private const int SAMPLES = 500;

        private readonly PirateShootRule _rule = new();

        [Test]
        public void ShouldFire_VisibleInRangeAfterThePause_Fires() {
            Assert.That(_rule.ShouldFire(20f, RANGE, true, 10.0, 9.5), Is.True);
        }

        [Test]
        public void ShouldFire_HiddenTooFarOrDuringThePause_DoesNotFire() {
            Assert.That(_rule.ShouldFire(20f, RANGE, false, 10.0, 9.5), Is.False);
            Assert.That(_rule.ShouldFire(31f, RANGE, true, 10.0, 9.5), Is.False);
            Assert.That(_rule.ShouldFire(20f, RANGE, true, 10.0, 10.5), Is.False);
        }

        [Test]
        public void PickNextShotAt_StaysWithinThePause() {
            System.Random random = new(3);
            for (int i = 0; i < SAMPLES; i++)
                Assert.That(_rule.PickNextShotAt(100.0, 1.5f, 3f, random), Is.InRange(101.5, 103.0));
        }

        [Test]
        public void Spread_StaysInsideTheCone_AndIsNotAlwaysDeadOn() {
            System.Random random = new(5);
            Vector3 direction = new(1f, 0.2f, -0.5f);
            float largest = 0f;
            for (int i = 0; i < SAMPLES; i++) {
                Vector3 shot = _rule.Spread(direction, SPREAD, random);
                float angle = Vector3.Angle(direction, shot);
                Assert.That(angle, Is.LessThanOrEqualTo(SPREAD + 0.01f));
                Assert.That(shot.magnitude, Is.EqualTo(1f).Within(1e-4f));
                largest = Mathf.Max(largest, angle);
            }

            Assert.That(largest, Is.GreaterThan(SPREAD * 0.5f));
        }

        [Test]
        public void Spread_Zero_GoesStraight_StraightUpWorksToo() {
            Assert.That(Vector3.Angle(_rule.Spread(Vector3.forward * 3f, 0f, new System.Random(1)), Vector3.forward), Is.LessThan(0.01f));
            Assert.That(Vector3.Angle(_rule.Spread(Vector3.up, SPREAD, new System.Random(1)), Vector3.up), Is.LessThanOrEqualTo(SPREAD + 0.01f));
        }
    }
}
