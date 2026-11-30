using Features.TelescopeModule.Models;
using NUnit.Framework;

namespace Features.TelescopeModule.Editor.Tests {
    // One player holds one telescope; another can be taken after leaving it.
    public sealed class TelescopeObserversModelTests {
        private const uint PLAYER = 7;
        private const uint OTHER_PLAYER = 8;

        [Test]
        public void APlayerHoldsOneTelescopeAtATime() {
            TelescopeObserversModel model = new();
            Assert.IsTrue(model.TryAdd(PLAYER));
            Assert.IsFalse(model.TryAdd(PLAYER));
            Assert.IsTrue(model.TryAdd(OTHER_PLAYER));

            model.Remove(PLAYER);

            Assert.IsTrue(model.TryAdd(PLAYER));
        }
    }
}
