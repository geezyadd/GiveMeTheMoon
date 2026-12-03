using Features.TelescopeModule.Core;
using NUnit.Framework;

namespace Features.TelescopeModule.Editor.Tests {
    public sealed class TelescopeGiveUpHoldTests {
        private const float SECONDS = 2f;
        private const float STEP = 0.5f;

        private TelescopeGiveUpHold _hold;

        [SetUp]
        public void SetUp() =>
            _hold = new TelescopeGiveUpHold(SECONDS);

        [Test]
        public void WhenTheButtonIsPressedShort_ThenNothingHappens() {
            Assert.IsFalse(_hold.Advance(true, STEP));
            Assert.IsFalse(_hold.Advance(false, STEP));

            Assert.AreEqual(0f, _hold.Progress);
        }

        [Test]
        public void WhenTheButtonIsHeldForTheHoldTime_ThenItCompletesOnce() {
            for (int i = 0; i < 3; i++)
                Assert.IsFalse(_hold.Advance(true, STEP));

            Assert.AreEqual(0.75f, _hold.Progress, 0.001f);
            Assert.IsTrue(_hold.Advance(true, STEP));
            Assert.IsFalse(_hold.Advance(true, STEP));
        }

        [Test]
        public void WhenTheButtonIsLetGoBeforeTheEnd_ThenTheHoldStartsOver() {
            _hold.Advance(true, SECONDS - STEP);
            _hold.Advance(false, STEP);

            Assert.IsFalse(_hold.Advance(true, STEP));
            Assert.AreEqual(STEP / SECONDS, _hold.Progress, 0.001f);
        }
    }
}
