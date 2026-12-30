using NUnit.Framework;

namespace Features.PlaneModule.Editor.Tests {
    public sealed class PlaneViewLeanTests {
        private const float STEP = 0.02f;

        [TestCase(1f, 0f)]
        [TestCase(0f, -40f)]
        public void WhenThePlaneGoesRight_ThenTheViewLeansRightAndComesBack(float side, float bank) {
            PlaneViewLeanSettings settings = new();
            PlaneViewLean lean = new(settings);
            Hold(lean, side, bank);
            Assert.Less(lean.Degrees, -5f);
            Assert.GreaterOrEqual(lean.Degrees, -settings.MostDegrees);

            Hold(lean, 0f, 0f);
            Assert.AreEqual(0f, lean.Degrees, 0.1f);
        }

        private static void Hold(PlaneViewLean lean, float side, float bank) {
            for (float time = 0f; time < 2f; time += STEP)
                lean.Step(side, bank, STEP);
        }
    }
}
