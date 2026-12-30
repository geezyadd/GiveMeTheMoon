using Features.DiveModule.Progress;
using NUnit.Framework;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveExperienceRuleTests {
        private static readonly int[] Totals = { 25, 90, 180 };

        [TestCase(0, 1)]
        [TestCase(24, 1)]
        [TestCase(25, 2)]
        [TestCase(100, 3)]
        [TestCase(5000, 4)]
        public void ExperienceOpensTiers(int experience, int tier) =>
            Assert.AreEqual(tier, DiveExperienceRule.TierAt(Totals, 1, experience));

        [Test]
        public void ProgressIsCountedFromTheTiersOwnBeginning() {
            Assert.IsTrue(DiveExperienceRule.TryGetNext(Totals, 1, 2, 40, out int gained, out int needed));
            Assert.AreEqual(15, gained);
            Assert.AreEqual(65, needed);
        }

        [Test]
        public void TheLastTierHasNoNext() {
            Assert.IsFalse(DiveExperienceRule.TryGetNext(Totals, 1, 4, 500, out _, out _));
            Assert.IsFalse(DiveExperienceRule.TryGetNext(Totals, 1, int.MaxValue, 500, out _, out _));
        }
    }
}
