using Features.ShopModule.Scripts.Core;
using NUnit.Framework;

namespace Features.ShopModule.Editor.Tests {
    public sealed class ShopThrowQueueTests {
        private const uint BUYER = 1;
        private const uint OTHER = 2;

        [Test]
        public void WhenTheWindowIsOpen_ThenNothingIsThrown() {
            ShopThrowQueue<string> queue = OpenWith("drill");
            Assert.IsFalse(queue.TryTake(100f, 0.4f, out _));
        }

        [Test]
        public void WhenTheWindowCloses_ThenTheItemsComeOneByOneInTheOrderBought() {
            ShopThrowQueue<string> queue = OpenWith("drill", "laser");
            queue.CloseShop(BUYER, 10f, 0.3f);

            Assert.IsFalse(queue.TryTake(10.2f, 0.4f, out _));
            Assert.IsTrue(queue.TryTake(10.3f, 0.4f, out string first));
            Assert.AreEqual("drill", first);
            Assert.IsFalse(queue.TryTake(10.5f, 0.4f, out _));
            Assert.IsTrue(queue.TryTake(10.8f, 0.4f, out string second));
            Assert.AreEqual("laser", second);
            Assert.IsFalse(queue.TryTake(20f, 0.4f, out _));
        }

        [Test]
        public void WhenAnotherBuyerStillShops_ThenTheOneWhoClosedGetsTheirs() {
            ShopThrowQueue<string> queue = OpenWith("drill");
            queue.OpenShop(OTHER);
            queue.Add(OTHER, "laser");
            queue.CloseShop(OTHER, 10f, 0f);

            Assert.IsTrue(queue.TryTake(10f, 0.4f, out string thrown));
            Assert.AreEqual("laser", thrown);
            Assert.IsFalse(queue.TryTake(20f, 0.4f, out _));
        }

        private static ShopThrowQueue<string> OpenWith(params string[] items) {
            var queue = new ShopThrowQueue<string>();
            queue.OpenShop(BUYER);
            foreach (string item in items)
                queue.Add(BUYER, item);
            return queue;
        }
    }
}
