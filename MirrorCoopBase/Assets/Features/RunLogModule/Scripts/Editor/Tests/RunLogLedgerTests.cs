using NUnit.Framework;

namespace Features.RunLogModule.Editor.Tests {
    public sealed class RunLogLedgerTests {
        private const float SECOND = 1f;

        [Test]
        public void WhenEveryChangeIsWrittenDown_ThenThereIsNoDifference() {
            RunLogLedger ledger = Settled(10d);

            Assert.IsFalse(ledger.TryFindDifference(25d, 15d, SECOND, out _));
        }

        [Test]
        public void WhenSomethingIsNotWrittenDown_ThenItIsToldOnce() {
            RunLogLedger ledger = Settled(10d);

            Assert.IsTrue(ledger.TryFindDifference(4d, 0d, SECOND, out double difference));
            Assert.AreEqual(-6d, difference, 0.001d);
            Assert.IsFalse(ledger.TryFindDifference(4d, 0d, SECOND, out _));
        }

        [Test]
        public void WhenTheNoteComesAMomentLater_ThenThereIsNoDifference() {
            RunLogLedger ledger = Settled(10d);

            Assert.IsFalse(ledger.TryFindDifference(12d, 0d, 0.1f, out _));
            Assert.IsFalse(ledger.TryFindDifference(12d, 2d, SECOND, out _));
        }

        // The first seconds only take the amount as it is.
        private static RunLogLedger Settled(double amount) {
            RunLogLedger ledger = new();
            ledger.TryFindDifference(amount, 0d, 4.9f, out _);
            ledger.TryFindDifference(amount, 0d, 0.2f, out _);
            return ledger;
        }
    }
}
