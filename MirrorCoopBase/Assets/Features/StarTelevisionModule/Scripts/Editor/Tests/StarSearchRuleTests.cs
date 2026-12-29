using Features.StarTelevisionModule.Search;
using NUnit.Framework;

namespace Features.StarTelevisionModule.Editor.Tests {
    public sealed class StarSearchRuleTests {
        [TestCase(0, 0, 3, false, 3, TestName = "AsManyAsPlayers")]
        [TestCase(1, 0, 3, false, 3, TestName = "GrowsWithPlayersBeforeTheStart")]
        [TestCase(2, 0, 4, true, 2, TestName = "DoesNotGrowOnceBegun")]
        [TestCase(4, 1, 2, true, 2, TestName = "WhoeverLeavesTakesOne")]
        [TestCase(4, 3, 2, true, 3, TestName = "FoundOnesAreNeverTaken")]
        [TestCase(0, 0, 9, false, 4, TestName = "NoMoreThanTelescopes")]
        [TestCase(0, 0, 0, false, 1, TestName = "AlwaysOne")]
        public void WantedCount(int count, int found, int players, bool isBegun, int wanted) =>
            Assert.AreEqual(wanted, StarSearchRule.WantedCount(count, found, players, 4, isBegun));

        [Test]
        public void EverybodyGetsTheirOwn() {
            StarSearchEntry[] entries = { new("a"), new("b") };

            Assert.AreEqual("b", StarSearchRule.PickFor(entries, new[] { "a", "" }));
        }

        [Test]
        public void WithNoneFreeTheyLookForOneTogether() {
            StarSearchEntry[] entries = { new("a") { FoundAt = 1d }, new("b") };

            Assert.AreEqual("b", StarSearchRule.PickFor(entries, new[] { "b" }));
        }

        [Test]
        public void NothingIsLeftOnceAllAreFound() {
            StarSearchEntry[] entries = { new("a") { FoundAt = 0d } };

            Assert.IsNull(StarSearchRule.PickFor(entries, new string[0]));
        }
    }
}
