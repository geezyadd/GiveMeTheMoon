using System.Collections.Generic;
using Features.DiveModule.Veins;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveRockVeinRuleTests {
        [TestCase(2)]
        [TestCase(4)]
        public void WhenSpotsArePicked_ThenTheyAreOnDifferentSides(int count) {
            Vector3[] sides = { Vector3.up, Vector3.down, Vector3.left, Vector3.right };
            var candidates = new List<Vector3>();
            foreach (Vector3 side in sides) {
                for (int i = 0; i < 5; i++)
                    candidates.Add(side + Vector3.one * (i * 0.01f));
            }

            var spots = new List<Vector3>();
            DiveRockVeinRule.PickSpots(candidates, count, 0.3f, spots);

            Assert.That(spots.Count, Is.EqualTo(count));
            for (int i = 0; i < count; i++) {
                for (int j = i + 1; j < count; j++)
                    Assert.That(Vector3.Distance(spots[i], spots[j]), Is.GreaterThan(1f));
            }
        }

        [Test]
        public void WhenHitIsNearAVein_ThenTheNearestClosedOneTakesIt() {
            var veins = new List<DiveRockVein> {
                new(Vector3.right, 0f),
                new(Vector3.up, 0.5f),
                new(Vector3.left, 1f)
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
