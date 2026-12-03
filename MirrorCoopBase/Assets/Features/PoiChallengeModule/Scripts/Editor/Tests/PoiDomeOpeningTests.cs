using NUnit.Framework;

namespace Features.PoiChallengeModule.Editor.Tests {
    public sealed class PoiDomeOpeningTests {
        [Test]
        public void AClosedDomeStaysClosed() {
            PoiDomeOpening opening = new(PoiDomeOpening.ClosedTime, 1f);

            Assert.IsFalse(opening.HasBegun);
            Assert.AreEqual(0f, opening.Fraction(100d));
            Assert.IsFalse(opening.IsFullyOpen(100d));
        }

        [Test]
        public void ADomeOpensOverItsTimeFromTheServerTime() {
            PoiDomeOpening opening = new(10d, 1f);

            Assert.AreEqual(0f, opening.Fraction(9d));
            Assert.AreEqual(0.5f, opening.Fraction(10.5d), 1e-4f);
            Assert.IsFalse(opening.IsFullyOpen(10.9d));
            Assert.IsTrue(opening.IsFullyOpen(11d));
            Assert.AreEqual(1f, opening.Fraction(50d));
        }

        // A player who joins long after it opened sees it open at once.
        [Test]
        public void ALateLookFindsItOpen() =>
            Assert.IsTrue(new PoiDomeOpening(10d, 1f).IsFullyOpen(1000d));
    }
}
