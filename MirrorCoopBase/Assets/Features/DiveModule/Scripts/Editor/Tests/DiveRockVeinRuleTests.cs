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
        public void WhenAVeinIsHit_ThenTheRockTakesItsDamageAtOnce() {
            DiveRockVeinStrike strike = DiveRockVeinRule.Strike(1f, 10f, 100f, 250f);

            Assert.That(strike.RockDamage, Is.EqualTo(25f).Within(0.001f));
            Assert.That(strike.HealthShare, Is.EqualTo(0.9f).Within(0.0001f));
            Assert.That(strike.DamageLeft, Is.Zero);
        }

        [Test]
        public void WhenAHitIsBiggerThanTheVein_ThenTheVeinOpensAndTheRestIsLeft() {
            DiveRockVeinStrike strike = DiveRockVeinRule.Strike(0.5f, 80f, 100f, 250f);

            Assert.That(strike.HealthShare, Is.Zero);
            Assert.That(strike.RockDamage, Is.EqualTo(125f).Within(0.001f));
            Assert.That(strike.DamageLeft, Is.EqualTo(30f).Within(0.001f));
        }

        [TestCase(120f, 240f, 1f, 120)]
        [TestCase(240f, 500f, 1f, 240)]
        [TestCase(350f, 830f, 4f, 88)]
        [TestCase(750f, 1400f, 2f, 375)]
        public void WhenAVeinIsDrilledOpen_ThenItsHitsDoItsWholeDamage(float veinHealth, float veinDamage, float hit, int hits) {
            float share = 1f;
            float rockDamage = 0f;
            int count = 0;
            while (share > 0f && count < 10000) {
                DiveRockVeinStrike strike = DiveRockVeinRule.Strike(share, hit, veinHealth, veinDamage);
                share = strike.HealthShare;
                rockDamage += strike.RockDamage;
                count++;
            }

            Assert.That(count, Is.EqualTo(hits));
            Assert.That(rockDamage, Is.EqualTo(veinDamage).Within(0.05f));
        }

        [Test]
        public void WhenAKindHasVeins_ThenTheyHaveHealthAndDamage() {
            var configuration = UnityEditor.AssetDatabase.LoadAssetAtPath<DiveAsteroidFieldConfiguration>(
                "Assets/Features/DiveModule/GameResources/Configurations/DiveAsteroidFieldConfiguration_Default.asset");
            foreach (DiveAsteroidSizeClass sizeClass in configuration.SizeClasses) {
                if (sizeClass.VeinCount == 0)
                    continue;

                Assert.That(sizeClass.VeinHealth, Is.GreaterThan(0f), sizeClass.Name);
                Assert.That(sizeClass.VeinDamage, Is.GreaterThan(0f), sizeClass.Name);
            }
        }
    }
}
