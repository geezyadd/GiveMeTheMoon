using Features.SettingsModule.Video;
using NUnit.Framework;

namespace Features.SettingsModule.Editor.Tests {
    public sealed class DynamicResolutionTests {
        private const float BUDGET = 16f;
        private const float DELTA = 0.016f;

        private DynamicResolutionOptions _options;
        private DynamicResolution _resolution;

        [SetUp]
        public void SetUp() {
            _options = new DynamicResolutionOptions();
            _resolution = new DynamicResolution(_options);
        }

        [Test]
        public void WhenTheCardIsLate_ThenTheScaleFalls_AndComesBackAfterwards() {
            Run(fixedMilliseconds: 4f, pixelMilliseconds: 18f, chosenScale: 1f, seconds: 5f);
            Assert.That(_resolution.Scale, Is.LessThan(0.85f));

            Run(4f, 4f, 1f, 30f);
            Assert.That(_resolution.Scale, Is.EqualTo(1f).Within(0.001f));
        }

        [Test]
        public void ItNeverGoesBelowTheLowest_NorAboveThePlayersScale() {
            Run(40f, 40f, 1f, 5f);
            Assert.That(_resolution.Scale, Is.EqualTo(_options.MinScale).Within(0.001f));

            _resolution.Reset(0.5f);
            Run(40f, 40f, 0.5f, 5f);
            Assert.That(_resolution.Scale, Is.EqualTo(0.5f).Within(0.001f));
            Run(1f, 1f, 0.5f, 5f);
            Assert.That(_resolution.Scale, Is.EqualTo(0.5f).Within(0.001f));
        }

        [Test]
        public void ItSettles_InsteadOfSwinging() {
            Run(5f, 15f, 1f, 10f);

            Assert.That(Run(5f, 15f, 1f, 20f), Is.Zero);
        }

        [Test]
        public void WhenThereIsNoTime_ThenNothingChanges() {
            Assert.That(_resolution.Step(0f, BUDGET, 1f, 10f), Is.False);
            Assert.That(_resolution.Scale, Is.EqualTo(1f));
        }

        // A card whose frame costs a fixed part and one by the pixel. How many times the scale changed.
        private int Run(float fixedMilliseconds, float pixelMilliseconds, float chosenScale, float seconds) {
            int changes = 0;
            for (float time = 0f; time < seconds; time += DELTA)
                if (_resolution.Step(fixedMilliseconds + pixelMilliseconds * _resolution.Scale * _resolution.Scale, BUDGET,
                        chosenScale, DELTA))
                    changes++;

            return changes;
        }
    }
}
