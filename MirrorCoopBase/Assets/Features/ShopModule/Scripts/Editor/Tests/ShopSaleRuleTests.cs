using Features.ShopModule.Scripts.Core;
using NUnit.Framework;

namespace Features.ShopModule.Editor.Tests {
    // Selling a module: full price when it was bought at this station, half otherwise (rounded down), nothing for free.
    public sealed class ShopSaleRuleTests {
        private readonly ShopSaleRule _rule = new ShopSaleRule();

        [Test]
        public void BoughtHere_SellsAtFullPrice() =>
            Assert.AreEqual(250, _rule.Evaluate(250, true));

        [Test]
        public void BoughtElsewhere_SellsAtHalfPriceRoundedDown() =>
            Assert.AreEqual(75, _rule.Evaluate(150, false));

        [Test]
        public void OddPrice_HalfRoundsDown() =>
            Assert.AreEqual(12, _rule.Evaluate(25, false));

        [Test]
        public void FreeModule_SellsForNothing() =>
            Assert.AreEqual(0, _rule.Evaluate(0, true));
    }
}
