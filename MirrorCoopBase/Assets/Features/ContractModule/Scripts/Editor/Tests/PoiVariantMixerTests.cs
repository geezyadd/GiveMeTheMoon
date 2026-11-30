using System;
using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using NUnit.Framework;

namespace Features.ContractModule.Editor.Tests {
    public sealed class PoiVariantMixerTests {
        private const int ROUNDS = 400;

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
            _mixer = new PoiVariantMixer(new ContractWeightedPicker());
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
            Random random = new(5);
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
                List<PoiVariantDefinition> first = _mixer.Mix(pool, rules, 4, new Random(seed));
                Assert.AreEqual(4, first.Count);
                CollectionAssert.AreEqual(first, _mixer.Mix(pool, rules, 4, new Random(seed)));
            }
        }

        [Test]
        public void ForbiddenRepeatsGiveDistinctVariantsAndStopWhenThePoolRunsOut() {
            List<ContractWeightedEntry<PoiVariantDefinition>> pool = Pool(5f, 1f, 1f);
            PoiMixingRules rules = new(true, new List<PoiVariantDefinition>(), 0);

            for (int seed = 0; seed < ROUNDS; seed++) {
                List<PoiVariantDefinition> mixed = _mixer.Mix(pool, rules, 3, new Random(seed));
                CollectionAssert.AllItemsAreUnique(mixed);
                Assert.AreEqual(3, mixed.Count);
            }

            Assert.AreEqual(3, _mixer.Mix(pool, rules, 5, new Random(1)).Count);
        }

        [Test]
        public void NoVariantGoesPastItsMaximum() {
            List<ContractWeightedEntry<PoiVariantDefinition>> pool = Pool(20f, 1f, 1f);
            PoiMixingRules rules = new(false, new List<PoiVariantDefinition>(), 2);

            for (int seed = 0; seed < ROUNDS; seed++) {
                List<PoiVariantDefinition> mixed = _mixer.Mix(pool, rules, 5, new Random(seed));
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
                List<PoiVariantDefinition> mixed = _mixer.Mix(pool, rules, 3, new Random(seed));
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
                List<PoiVariantDefinition> mixed = _mixer.Mix(pool, rules, 2, new Random(seed));
                Assert.IsTrue(mixed.Contains(_b) || mixed.Contains(_c), $"seed {seed}");
            }
        }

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
