using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Features.ContractModule.Editor.Tests {
    public sealed class PoiVariantMixerTests {
        private const int ROUNDS = 400;

        private static readonly PoiMixingConditions _solo = new(1, 0);

        private ContractTestAssets _assets;
        private PoiVariantDefinition _a;
        private PoiVariantDefinition _b;
        private PoiVariantDefinition _c;
        private PoiVariantMixer _mixer;

        [SetUp]
        public void SetUp() {
            _assets = new ContractTestAssets();
            _a = _assets.CreateVariant("a");
            _b = _assets.CreateVariant("b");
            _c = _assets.CreateVariant("c");
            _mixer = new PoiVariantMixer(new ContractWeightedPicker(), new PoiVariantAvailabilityRule());
        }

        [TearDown]
        public void TearDown() =>
            _assets.DestroyAll();

        [Test]
        public void WeightedPickFollowsTheWeightsAndSkipsZeroWeightsAndDisallowedItems() {
            ContractWeightedPicker picker = new();
            List<ContractWeightedEntry<PoiVariantDefinition>> pool = new() {
                new ContractWeightedEntry<PoiVariantDefinition>(_a, 3f),
                new ContractWeightedEntry<PoiVariantDefinition>(_b, 1f),
                new ContractWeightedEntry<PoiVariantDefinition>(_c, 0f)
            };
            int[] counts = new int[3];
            System.Random random = new(5);
            for (int i = 0; i < 4000; i++)
                counts[picker.PickIndex(pool, new[] { true, true, true }, random)]++;

            Assert.AreEqual(0, counts[2]);
            Assert.That(counts[0] / (float)counts[1], Is.InRange(2.5f, 3.6f));
            Assert.AreEqual(1, picker.PickIndex(pool, new[] { false, true, true }, random));
            Assert.AreEqual(-1, picker.PickIndex(pool, new[] { false, false, true }, random));
        }

        [Test]
        public void MixGivesTheCountFromTheSameSeedTheSameWay() {
            List<ContractWeightedEntry<PoiVariantDefinition>> pool = Pool(1f, 1f, 1f);
            PoiMixingRules rules = new(false, new List<PoiVariantDefinition>(), 0);

            for (int seed = 0; seed < 50; seed++) {
                List<PoiVariantDefinition> first = _mixer.Mix(pool, rules, 4, _solo, new System.Random(seed));
                Assert.AreEqual(4, first.Count);
                CollectionAssert.AreEqual(first, _mixer.Mix(pool, rules, 4, _solo, new System.Random(seed)));
            }
        }

        [Test]
        public void ForbiddenRepeatsGiveDistinctVariantsWhileThePoolHasThem() {
            List<ContractWeightedEntry<PoiVariantDefinition>> pool = Pool(5f, 1f, 1f);
            PoiMixingRules rules = new(true, new List<PoiVariantDefinition>(), 0);

            for (int seed = 0; seed < ROUNDS; seed++) {
                List<PoiVariantDefinition> mixed = _mixer.Mix(pool, rules, 3, _solo, new System.Random(seed));
                CollectionAssert.AllItemsAreUnique(mixed);
                Assert.AreEqual(3, mixed.Count);
            }
        }

        [Test]
        public void APoolThatRunsOutStillGivesTheFullCountPastTheLimitWithAWarning() {
            List<ContractWeightedEntry<PoiVariantDefinition>> pool = Pool(5f, 1f, 1f);
            PoiMixingRules rules = new(true, new List<PoiVariantDefinition>(), 0);

            LogAssert.Expect(LogType.Warning, new Regex("Not enough POI variants"));
            List<PoiVariantDefinition> mixed = _mixer.Mix(pool, rules, 5, _solo, new System.Random(1));

            Assert.AreEqual(5, mixed.Count);
            Assert.Greater(Count(mixed, _a), 0);
            Assert.Greater(Count(mixed, _b), 0);
            Assert.Greater(Count(mixed, _c), 0);
        }

        [Test]
        public void TooFewAvailableVariantsRepeatOnlyTheAvailableOnes() {
            SetMinPlayers(_b, 2);
            SetMinLoopIndex(_c, 1);
            List<ContractWeightedEntry<PoiVariantDefinition>> pool = Pool(1f, 1f, 1f);
            PoiMixingRules rules = new(false, new List<PoiVariantDefinition>(), 0);

            for (int seed = 0; seed < 50; seed++) {
                List<PoiVariantDefinition> mixed = _mixer.Mix(pool, rules, 3, _solo, new System.Random(seed));
                Assert.AreEqual(3, mixed.Count);
                Assert.AreEqual(3, Count(mixed, _a));
            }
        }

        [Test]
        public void AVariantNeverComesUpBelowItsPlayersOrBeforeItsFlight() {
            SetMinPlayers(_b, 2);
            SetMinLoopIndex(_c, 1);
            List<ContractWeightedEntry<PoiVariantDefinition>> pool = Pool(1f, 100f, 100f);
            PoiMixingRules rules = new(false, new List<PoiVariantDefinition> { _b, _c }, 0);

            for (int seed = 0; seed < ROUNDS; seed++) {
                List<PoiVariantDefinition> mixed = _mixer.Mix(pool, rules, 3, _solo, new System.Random(seed));
                CollectionAssert.DoesNotContain(mixed, _b);
                CollectionAssert.DoesNotContain(mixed, _c);
            }

            CollectionAssert.Contains(_mixer.Mix(pool, rules, 3, new PoiMixingConditions(2, 0), new System.Random(3)), _b);
            CollectionAssert.DoesNotContain(_mixer.Mix(pool, rules, 3, new PoiMixingConditions(2, 0), new System.Random(3)), _c);
            CollectionAssert.Contains(_mixer.Mix(pool, rules, 3, new PoiMixingConditions(1, 1), new System.Random(3)), _c);
        }

        [Test]
        public void AGuaranteedVariantComesUpOnlyWhenItIsAvailable() {
            SetMinPlayers(_c, 3);
            List<ContractWeightedEntry<PoiVariantDefinition>> pool = Pool(1f, 1f, 0.1f);
            PoiMixingRules rules = new(false, new List<PoiVariantDefinition> { _c }, 0);

            for (int seed = 0; seed < ROUNDS; seed++) {
                CollectionAssert.DoesNotContain(_mixer.Mix(pool, rules, 3, new PoiMixingConditions(2, 0), new System.Random(seed)), _c);
                CollectionAssert.Contains(_mixer.Mix(pool, rules, 3, new PoiMixingConditions(3, 0), new System.Random(seed)), _c);
            }
        }

        [Test]
        public void VariantsNotUsedYetComeFirst() {
            List<ContractWeightedEntry<PoiVariantDefinition>> pool = Pool(100f, 1f, 1f);
            PoiMixingRules rules = new(false, new List<PoiVariantDefinition>(), 0);

            for (int seed = 0; seed < ROUNDS; seed++)
                CollectionAssert.AllItemsAreUnique(_mixer.Mix(pool, rules, 3, _solo, new System.Random(seed)));
        }

        [Test]
        public void TheSameSeedPlayersAndFlightMixTheSameWay() {
            SetMinPlayers(_b, 2);
            List<ContractWeightedEntry<PoiVariantDefinition>> pool = Pool(1f, 1f, 1f);
            PoiMixingRules rules = new(false, new List<PoiVariantDefinition>(), 0);
            PoiMixingConditions conditions = new(2, 1);

            for (int seed = 0; seed < 50; seed++)
                CollectionAssert.AreEqual(_mixer.Mix(pool, rules, 3, conditions, new System.Random(seed)), _mixer.Mix(pool, rules, 3, conditions, new System.Random(seed)));
        }

        [Test]
        public void NoVariantGoesPastItsMaximum() {
            List<ContractWeightedEntry<PoiVariantDefinition>> pool = Pool(20f, 1f, 1f);
            PoiMixingRules rules = new(false, new List<PoiVariantDefinition>(), 2);

            for (int seed = 0; seed < ROUNDS; seed++) {
                List<PoiVariantDefinition> mixed = _mixer.Mix(pool, rules, 5, _solo, new System.Random(seed));
                Assert.AreEqual(5, mixed.Count);
                Assert.LessOrEqual(Count(mixed, _a), 2);
                Assert.LessOrEqual(Count(mixed, _b), 2);
                Assert.LessOrEqual(Count(mixed, _c), 2);
            }
        }

        [Test]
        public void AGuaranteedVariantAlwaysAppearsAndNotAlwaysFirst() {
            List<ContractWeightedEntry<PoiVariantDefinition>> pool = Pool(50f, 50f, 0.1f);
            PoiMixingRules rules = new(false, new List<PoiVariantDefinition> { _c }, 0);
            int firstPlace = 0;

            for (int seed = 0; seed < ROUNDS; seed++) {
                List<PoiVariantDefinition> mixed = _mixer.Mix(pool, rules, 3, _solo, new System.Random(seed));
                CollectionAssert.Contains(mixed, _c);
                if (mixed[0] == _c)
                    firstPlace++;
            }

            Assert.Less(firstPlace, ROUNDS);
        }

        [Test]
        public void OneOfSeveralGuaranteedVariantsIsEnough() {
            List<ContractWeightedEntry<PoiVariantDefinition>> pool = Pool(100f, 1f, 1f);
            PoiMixingRules rules = new(true, new List<PoiVariantDefinition> { _b, _c }, 0);

            for (int seed = 0; seed < ROUNDS; seed++) {
                List<PoiVariantDefinition> mixed = _mixer.Mix(pool, rules, 2, _solo, new System.Random(seed));
                Assert.IsTrue(mixed.Contains(_b) || mixed.Contains(_c), $"seed {seed}");
            }
        }

        private static void SetMinPlayers(PoiVariantDefinition variant, int players) =>
            ContractTestAssets.SetInt(variant, "_minPlayers", players);

        private static void SetMinLoopIndex(PoiVariantDefinition variant, int loopIndex) =>
            ContractTestAssets.SetInt(variant, "_minLoopIndex", loopIndex);

        private List<ContractWeightedEntry<PoiVariantDefinition>> Pool(float a, float b, float c) =>
            new() {
                new ContractWeightedEntry<PoiVariantDefinition>(_a, a),
                new ContractWeightedEntry<PoiVariantDefinition>(_b, b),
                new ContractWeightedEntry<PoiVariantDefinition>(_c, c)
            };

        private static int Count(List<PoiVariantDefinition> mixed, PoiVariantDefinition variant) {
            int count = 0;
            foreach (PoiVariantDefinition item in mixed) {
                if (item == variant)
                    count++;
            }

            return count;
        }
    }
}
