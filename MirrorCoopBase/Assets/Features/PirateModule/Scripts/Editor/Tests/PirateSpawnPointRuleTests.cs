using System;
using System.Collections.Generic;
using System.Linq;
using Features.PirateModule.Core;
using NUnit.Framework;

namespace Features.PirateModule.Editor.Tests {
    public sealed class PirateSpawnPointRuleTests {
        private const int POINT_COUNT = 6;
        private const int SEED_COUNT = 50;

        private readonly PirateSpawnPointRule _rule = new();

        [Test]
        public void PickDistinct_GivesTheCountOfDifferentPointsInRange() {
            for (int seed = 0; seed < SEED_COUNT; seed++) {
                IReadOnlyList<int> picked = _rule.PickDistinct(3, POINT_COUNT, new Random(seed));

                Assert.That(picked.Count, Is.EqualTo(3));
                Assert.That(picked.Distinct().Count(), Is.EqualTo(3));
                Assert.That(picked.All(index => index >= 0 && index < POINT_COUNT), Is.True);
            }
        }

        [Test]
        public void PickDistinct_AsManyAsPoints_TakesEveryPoint() {
            IReadOnlyList<int> picked = _rule.PickDistinct(POINT_COUNT, POINT_COUNT, new Random(1));

            Assert.That(picked.OrderBy(index => index), Is.EqualTo(Enumerable.Range(0, POINT_COUNT)));
        }

        [Test]
        public void PickDistinct_Zero_GivesNone() =>
            Assert.That(_rule.PickDistinct(0, POINT_COUNT, new Random(1)), Is.Empty);

        [Test]
        public void PickDistinct_VariesWithTheRandom() {
            HashSet<int> firsts = new();
            for (int seed = 0; seed < SEED_COUNT; seed++)
                firsts.Add(_rule.PickDistinct(1, POINT_COUNT, new Random(seed))[0]);

            Assert.That(firsts.Count, Is.GreaterThan(1));
        }

        [Test]
        public void PickDistinct_MoreThanPoints_Throws() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => _rule.PickDistinct(POINT_COUNT + 1, POINT_COUNT, new Random(1)));

        [Test]
        public void PickDistinct_NegativeCount_Throws() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => _rule.PickDistinct(-1, POINT_COUNT, new Random(1)));
    }
}
