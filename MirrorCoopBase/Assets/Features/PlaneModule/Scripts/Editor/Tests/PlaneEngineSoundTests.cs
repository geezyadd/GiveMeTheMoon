using NUnit.Framework;

namespace Features.PlaneModule.Editor.Tests {
    public sealed class PlaneEngineSoundTests {
        private const float Cruise = -5f;
        private const float Boost = 0f;
        private const float Seconds = 1f;

        [Test]
        public void WhenItBoosts_ThenThePitchClimbsGraduallyToTheTop() {
            float half = Run(Cruise, 1f, 0.5f);

            Assert.AreEqual(-2.5f, half, 0.01f);
            Assert.AreEqual(Boost, Run(half, 1f, 2f), 0.001f);
        }

        [Test]
        public void WhenTheBoostIsOver_ThenThePitchComesBack() {
            Assert.AreEqual(-2.5f, Run(Boost, 0f, 0.5f), 0.01f);
            Assert.AreEqual(Cruise, Run(Boost, 0f, 2f), 0.001f);
        }

        [Test]
        public void WhenLoweredByFiveSemitones_ThenItIsAQuarterLower() {
            Assert.AreEqual(1f, PlaneEngineSound.PitchOf(0f), 0.0001f);
            Assert.AreEqual(0.7492f, PlaneEngineSound.PitchOf(Cruise), 0.001f);
        }

        private static float Run(float semitones, float boostShare, float seconds) {
            const float step = 0.01f;
            for (int i = 0; i < seconds / step - 0.5f; i++)
                semitones = PlaneEngineSound.StepSemitones(semitones, boostShare, Cruise, Boost, Seconds, step);
            return semitones;
        }
    }
}
