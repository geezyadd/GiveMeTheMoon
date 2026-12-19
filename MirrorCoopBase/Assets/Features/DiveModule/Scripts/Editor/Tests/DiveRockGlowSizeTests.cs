using NUnit.Framework;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveRockGlowSizeTests {
        private const float REFERENCE = 3f;

        [Test]
        public void SmallRockGlowsInFull() =>
            Assert.AreEqual(1f, DiveRockGlowSize.Share(2.5f, REFERENCE, 1.2f), 0.0001f);

        [Test]
        public void FalloffOfOneKeepsTheGlowsMetres() =>
            Assert.AreEqual(REFERENCE, 15f * DiveRockGlowSize.Share(15f, REFERENCE, 1f), 0.0001f);

        [Test]
        public void FalloffAboveOneMakesABiggerRocksGlowSmaller() =>
            Assert.Less(15f * DiveRockGlowSize.Share(15f, REFERENCE, 1.2f), 7f * DiveRockGlowSize.Share(7f, REFERENCE, 1.2f));

        [Test]
        public void BiggerRockShinesLouderUpToFull() {
            Assert.Less(DiveRockGlowSize.LoudestShine(2f, 13.5f, 0.25f), DiveRockGlowSize.LoudestShine(7f, 13.5f, 0.25f));
            Assert.AreEqual(1f, DiveRockGlowSize.LoudestShine(13.5f, 13.5f, 0.25f), 0.0001f);
            Assert.AreEqual(1f, DiveRockGlowSize.LoudestShine(15.5f, 13.5f, 0.25f), 0.0001f);
        }
    }
}
