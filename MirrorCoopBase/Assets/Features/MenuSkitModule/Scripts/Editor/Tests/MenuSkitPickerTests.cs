using NUnit.Framework;

namespace Features.MenuSkitModule.Editor.Tests {
    public sealed class MenuSkitPickerTests {
        [Test]
        public void Pick_NeverRepeatsTheLastOne() {
            float[] weights = { 1f, 1f, 1f };
            for (float roll = 0f; roll <= 1f; roll += 0.05f)
                Assert.AreNotEqual(1, MenuSkitPicker.Pick(weights, 1, roll));
        }

        [Test]
        public void Pick_FollowsTheWeights() {
            float[] weights = { 3f, 0f, 1f };
            Assert.AreEqual(0, MenuSkitPicker.Pick(weights, MenuSkitPicker.None, 0.7f));
            Assert.AreEqual(2, MenuSkitPicker.Pick(weights, MenuSkitPicker.None, 0.8f));
            Assert.AreEqual(2, MenuSkitPicker.Pick(weights, MenuSkitPicker.None, 1f));
        }

        [Test]
        public void Pick_NothingToPlay_IsNone() =>
            Assert.AreEqual(MenuSkitPicker.None, MenuSkitPicker.Pick(new[] { 1f, 0f }, 0, 0.5f));
    }
}
