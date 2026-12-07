using Features.ShopModule.Scripts.Core;
using NUnit.Framework;

namespace Features.ShopModule.Editor.Tests {
    // A bought module goes into an empty socket first, else over the cheapest other module; never over itself.
    public sealed class ShopModuleSlotRuleTests {
        private readonly ShopModuleSlotRule _rule = new ShopModuleSlotRule();

        [Test]
        public void EmptySocket_IsPickedFirst() =>
            Assert.AreEqual(1, _rule.Pick(new[] { Slot("propeller", 150), Empty() }, "rocket-engine"));

        [Test]
        public void AllFull_ReplacesTheCheapest() =>
            Assert.AreEqual(1, _rule.Pick(new[] { Slot("rocket-engine", 400), Slot("propeller", 150) }, "large-engine"));

        [Test]
        public void SameModule_IsNotReplacedByItself() =>
            Assert.AreEqual(0, _rule.Pick(new[] { Slot("propeller", 150), Slot("large-engine", 1000) }, "large-engine"));

        [Test]
        public void EverySocketHoldsIt_PicksNone() =>
            Assert.AreEqual(-1, _rule.Pick(new[] { Slot("propeller", 150), Slot("propeller", 150) }, "propeller"));

        [Test]
        public void NoSockets_PicksNone() =>
            Assert.AreEqual(-1, _rule.Pick(new ShopModuleSlot[0], "propeller"));

        private static ShopModuleSlot Slot(string id, long price) => new ShopModuleSlot(true, id, price);

        private static ShopModuleSlot Empty() => new ShopModuleSlot(false, null, 0);
    }
}
