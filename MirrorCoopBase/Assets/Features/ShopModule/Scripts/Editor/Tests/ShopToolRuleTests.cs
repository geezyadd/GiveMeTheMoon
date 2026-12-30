using Features.ShopModule.Scripts.Core;
using NUnit.Framework;

namespace Features.ShopModule.Editor.Tests {
    public sealed class ShopToolRuleTests {
        [TestCase(600, true, false)]
        [TestCase(600, false, true)]
        [TestCase(0, true, true)]
        [TestCase(0, false, true)]
        public void WhenAToolIsAskedFor_ThenAPaidOneInTheInventoryIsNotSoldAgain(long price, bool isCarried, bool canBuy) =>
            Assert.AreEqual(canBuy, ShopToolRule.CanBuy(price, isCarried));
    }
}
