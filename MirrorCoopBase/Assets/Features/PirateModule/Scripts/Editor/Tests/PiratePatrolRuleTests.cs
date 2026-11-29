using System.Collections.Generic;
using Features.PirateModule.Core;
using NUnit.Framework;

namespace Features.PirateModule.Editor.Tests {
    public sealed class PiratePatrolRuleTests {
        private const int TRIES = 300;

        private readonly PiratePatrolRule _rule = new();

        [Test]
        public void PickNextIsland_GoesOnlyToFreeIslands_OtherThanItsOwn() {
            bool[] taken = { false, true, false, true, false };
            HashSet<int> seen = new();
            System.Random random = new(3);
            for (int i = 0; i < TRIES; i++)
                seen.Add(_rule.PickNextIsland(0, taken, random));

            Assert.That(seen, Is.EquivalentTo(new[] { 2, 4 }));
        }

        [Test]
        public void PickNextIsland_EveryOtherTaken_GoesToAnyOther() {
            bool[] taken = { false, true, true };
            HashSet<int> seen = new();
            System.Random random = new(9);
            for (int i = 0; i < TRIES; i++)
                seen.Add(_rule.PickNextIsland(0, taken, random));

            Assert.That(seen, Is.EquivalentTo(new[] { 1, 2 }));
        }

        [Test]
        public void PickNextIsland_OnlyItsOwnIsland_GivesNone() =>
            Assert.That(_rule.PickNextIsland(0, new[] { false }, new System.Random(1)), Is.EqualTo(-1));

        [Test]
        public void PickNextIsland_NotOnAnIsland_MayPickAnyFree() {
            bool[] taken = { true, false, false };
            HashSet<int> seen = new();
            System.Random random = new(4);
            for (int i = 0; i < TRIES; i++)
                seen.Add(_rule.PickNextIsland(-1, taken, random));

            Assert.That(seen, Is.EquivalentTo(new[] { 1, 2 }));
        }
    }
}
