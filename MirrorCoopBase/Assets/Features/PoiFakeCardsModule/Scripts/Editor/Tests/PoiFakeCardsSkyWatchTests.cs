using Features.PoiFakeCardsModule.Core;
using NUnit.Framework;

namespace Features.PoiFakeCardsModule.Editor.Tests {
    public sealed class PoiFakeCardsSkyWatchTests {
        private const uint NOBODY = PoiFakeCardsSkyWatch.NOBODY;
        private const uint HOST = 5;
        private const uint FRIEND = 9;

        private PoiFakeCardsSkyWatch _watch;

        [SetUp]
        public void SetUp() =>
            _watch = new PoiFakeCardsSkyWatch();

        [Test]
        public void OnlyThePlayerWhoSitsDownGetsIt() {
            AssertChange(_watch.Step(NOBODY, 1), NOBODY, NOBODY);
            AssertChange(_watch.Step(HOST, 1), NOBODY, HOST);
            AssertChange(_watch.Step(HOST, 1), NOBODY, NOBODY);
        }

        [Test]
        public void GettingUpDyingLeavingOrBeingThrownOffTakesItBack() {
            _watch.Step(HOST, 1);

            AssertChange(_watch.Step(NOBODY, 1), HOST, NOBODY);
        }

        [Test]
        public void TheNextPlayerAtTheTelescopeGetsTheCurrentOne() {
            _watch.Step(HOST, 1);
            _watch.Step(NOBODY, 1);

            AssertChange(_watch.Step(FRIEND, 1), NOBODY, FRIEND);
        }

        [Test]
        public void AnotherPlayerTakingTheSeatAtOnceSwapsIt() {
            _watch.Step(HOST, 1);

            AssertChange(_watch.Step(FRIEND, 1), HOST, FRIEND);
        }

        [Test]
        public void ANewSetIsShownAgainToWhoStaysSeated() {
            _watch.Step(HOST, 1);

            AssertChange(_watch.Step(HOST, 2), NOBODY, HOST);
        }

        [Test]
        public void ASolvedRiddleTakesItBackAndShowsNothingMore() {
            _watch.Step(HOST, 1);

            AssertChange(_watch.Step(HOST, 0), HOST, NOBODY);
            AssertChange(_watch.Step(FRIEND, 0), NOBODY, NOBODY);
        }

        private static void AssertChange(PoiFakeCardsSkyChange change, uint hideFrom, uint showTo) {
            Assert.AreEqual(hideFrom, change.HideFrom, "hide from");
            Assert.AreEqual(showTo, change.ShowTo, "show to");
        }
    }
}
