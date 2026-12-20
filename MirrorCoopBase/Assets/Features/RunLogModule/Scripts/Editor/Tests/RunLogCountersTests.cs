using NUnit.Framework;

namespace Features.RunLogModule.Editor.Tests {
    public sealed class RunLogCountersTests {
        private const string PLAYER = "player";

        [Test]
        public void WhenAStatusWasTaken_ThenTheNextHasOnlyWhatCameAfterAndTheTotalKeepsAll() {
            RunLogCounters counters = new();
            counters.Add(PLAYER, "hooks", 2f);
            Assert.AreEqual(" hooks=2", counters.TakeRecent(PLAYER));
            counters.Add(PLAYER, "hooks", 3f);

            Assert.AreEqual(" hooks=3", counters.TakeRecent(PLAYER));
            Assert.AreEqual(" hooks=5", counters.FormatTotals(PLAYER));
        }

        [Test]
        public void WhenNothingWasCounted_ThenThereIsNothingToShow() {
            RunLogCounters counters = new();
            Assert.IsEmpty(counters.TakeRecent(PLAYER));
            Assert.AreEqual(0f, counters.Total(PLAYER, "hooks"));
        }
    }
}
