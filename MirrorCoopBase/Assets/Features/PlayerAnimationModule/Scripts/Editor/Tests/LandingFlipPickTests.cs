using NUnit.Framework;

namespace Features.PlayerAnimationModule.Editor.Tests {
    public sealed class LandingFlipPickTests {
        private const int COUNT = 4;

        [Test]
        public void WhenTwoPeersSeeTheSameFlights_ThenTheyPickTheSame() {
            var mine = new LandingFlipPick();
            var others = new LandingFlipPick();
            for (int seed = 100; seed < 130; seed++)
                Assert.AreEqual(mine.Next(seed, COUNT), others.Next(seed, COUNT));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void WhenSomersaultsGoOn_ThenAllAreShownAndNoneTwiceInARow(bool isSameFlight) {
            var pick = new LandingFlipPick();
            var shown = new int[COUNT];
            int last = -1;
            for (int i = 0; i < 100; i++) {
                int next = pick.Next(isSameFlight ? 5 : 5 + i, COUNT);
                Assert.AreNotEqual(last, next);
                shown[next]++;
                last = next;
            }

            foreach (int times in shown)
                Assert.Greater(times, 5);
        }
    }
}
