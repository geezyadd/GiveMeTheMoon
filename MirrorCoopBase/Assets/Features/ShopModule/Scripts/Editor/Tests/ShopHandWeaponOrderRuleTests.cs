using Features.ShopModule.Scripts.Core;
using NUnit.Framework;

namespace Features.ShopModule.Editor.Tests {
    public sealed class ShopHandWeaponOrderRuleTests {
        [TestCase(0, 0, true)]
        [TestCase(1, 0, false)]
        [TestCase(1, 1, true)]
        [TestCase(2, 1, false)]
        [TestCase(0, 3, true)]
        public void WhenSoldInOrder_ThenOnlyTheNextOneAndTheBoughtOnesCanBeBought(int index, int bought, bool canBuy) =>
            Assert.AreEqual(canBuy, ShopHandWeaponOrderRule.CanBuy(index, bought, true));

        [Test]
        public void WhenNotSoldInOrder_ThenAnyCanBeBought() =>
            Assert.IsTrue(ShopHandWeaponOrderRule.CanBuy(3, 0, false));

        [TestCase(0, 0, 1)]
        [TestCase(0, 2, 2)]
        [TestCase(2, 2, 3)]
        public void WhenOneIsBought_ThenTheCountNeverGoesBack(int index, int bought, int after) =>
            Assert.AreEqual(after, ShopHandWeaponOrderRule.AfterPurchase(index, bought));
    }
}
