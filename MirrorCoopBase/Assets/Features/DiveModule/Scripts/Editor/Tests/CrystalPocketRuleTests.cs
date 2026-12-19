using NUnit.Framework;

namespace Features.DiveModule.Editor.Tests {
    public sealed class CrystalPocketRuleTests {
        [TestCase(5, 0, 20, 5)]
        [TestCase(5, 17, 20, 3)]
        [TestCase(5, 20, 20, 0)]
        [TestCase(5, 30, 20, 0)]
        public void WhenCrystalsAreOffered_ThenOnlyTheRoomLeftIsTaken(int offered, int carried, int capacity, int fitting) =>
            Assert.AreEqual(fitting, CrystalPocketRule.Fitting(offered, carried, capacity));

        [TestCase(10, 10, 83, 83)]
        [TestCase(4, 10, 83, 33)]
        public void WhenCrystalsArePickedUp_ThenTheyAreWorthTheirShare(int crystals, int all, long worth, long share) =>
            Assert.AreEqual(share, CrystalPocketRule.WorthOf(crystals, all, worth));

        [TestCase(10, 80, 40, 5)]
        [TestCase(10, 80, 79, 1)]
        [TestCase(10, 80, 80, 0)]
        public void WhenWorthIsSold_ThenTheSameShareOfCrystalsIsLeft(int carried, long worth, long sold, int left) =>
            Assert.AreEqual(left, CrystalPocketRule.LeftAfterSale(carried, worth, sold));
    }
}
