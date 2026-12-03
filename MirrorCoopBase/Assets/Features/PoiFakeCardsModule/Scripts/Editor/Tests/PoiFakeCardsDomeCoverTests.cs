using Features.PoiFakeCardsModule.Core;
using NUnit.Framework;

namespace Features.PoiFakeCardsModule.Editor.Tests {
    public sealed class PoiFakeCardsDomeCoverTests {
        private const float SECONDS = 1f;
        private const double CHANGED_AT = 10d;

        [Test]
        public void WhenTheDomeCloses_ThenItCoversOverItsTimeAndIsClosedOnlyAtTheEnd() {
            PoiFakeCardsDomeCover cover = new(true, CHANGED_AT, SECONDS);

            Assert.AreEqual(0f, cover.Fraction(CHANGED_AT));
            Assert.AreEqual(0.5f, cover.Fraction(CHANGED_AT + 0.5d), 0.001f);
            Assert.IsFalse(cover.IsFullyClosed(CHANGED_AT + 0.5d));
            Assert.IsTrue(cover.IsFullyClosed(CHANGED_AT + SECONDS));
        }

        [Test]
        public void WhenTheDomeOpens_ThenItUncoversOverItsTimeAndIsNeverClosed() {
            PoiFakeCardsDomeCover cover = new(false, CHANGED_AT, SECONDS);

            Assert.AreEqual(1f, cover.Fraction(CHANGED_AT));
            Assert.AreEqual(0f, cover.Fraction(CHANGED_AT + SECONDS));
            Assert.IsFalse(cover.IsFullyClosed(CHANGED_AT + SECONDS));
        }

        [Test]
        public void WhenALateJoinerLooksLongAfterTheChange_ThenTheDomeIsAsItEnded() {
            Assert.AreEqual(1f, new PoiFakeCardsDomeCover(true, CHANGED_AT, SECONDS).Fraction(CHANGED_AT + 100d));
            Assert.AreEqual(0f, new PoiFakeCardsDomeCover(false, CHANGED_AT, SECONDS).Fraction(CHANGED_AT + 100d));
        }
    }
}
