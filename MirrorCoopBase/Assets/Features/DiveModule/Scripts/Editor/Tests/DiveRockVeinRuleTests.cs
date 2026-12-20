using System.Collections.Generic;
using Features.DiveModule.Veins;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveRockVeinRuleTests {
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        public void WhenVeinsAreLaid_ThenNoTwoAreOnTheSameSide(int count) {
            for (int i = 0; i < count; i++) {
                Assert.That(DiveRockVeinRule.Direction(i, count).magnitude, Is.EqualTo(1f).Within(0.001f));
                for (int j = i + 1; j < count; j++)
                    Assert.That(Vector3.Angle(DiveRockVeinRule.Direction(i, count), DiveRockVeinRule.Direction(j, count)),
                        Is.GreaterThan(60f));
            }
        }

        [Test]
        public void WhenHitIsNearAVein_ThenTheNearestClosedOneTakesIt() {
            var veins = new List<DiveRockVein> {
                new(Vector3.right, Vector3.right, 0f),
                new(Vector3.up, Vector3.up, 0.5f),
                new(Vector3.left, Vector3.left, 1f)
            };

            Assert.That(DiveRockVeinRule.ClosedVeinAt(veins, Vector3.up * 0.9f, 0.2f), Is.EqualTo(1));
            Assert.That(DiveRockVeinRule.ClosedVeinAt(veins, Vector3.right, 0.2f), Is.EqualTo(DiveRockVeinRule.NO_VEIN));
            Assert.That(DiveRockVeinRule.ClosedVeinAt(veins, Vector3.right, float.MaxValue), Is.EqualTo(1));
            Assert.That(DiveRockVeinRule.CountOpen(veins), Is.EqualTo(1));
        }

        [Test]
        public void WhenEveryVeinIsDrilled_ThenItTakesTheMultiplierLessThanTheRock() =>
            Assert.That(DiveRockVeinRule.Health(3000f, 4, 4f) * 4, Is.EqualTo(750f).Within(0.01f));
    }
}
