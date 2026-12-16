using Features.OxygenModule.Scripts;
using NUnit.Framework;

namespace Features.OxygenModule.Editor.Tests {
    public sealed class OxygenRuleTests {
        [Test]
        public void WhenOffPlatform_ThenAirRunsDownASecondPerSecond() =>
            Assert.That(OxygenRule.Step(10f, 30f, true, 3f, 2f), Is.EqualTo(8f).Within(0.0001f));

        [Test]
        public void WhenOffPlatformLongerThanTheAir_ThenItStopsAtZero() =>
            Assert.That(OxygenRule.Step(1f, 30f, true, 3f, 5f), Is.EqualTo(0f));

        [Test]
        public void WhenOnPlatform_ThenAnEmptyTankFillsOverTheRefillTime() {
            float oxygen = 0f;
            for (int i = 0; i < 30; i++)
                oxygen = OxygenRule.Step(oxygen, 30f, false, 3f, 0.1f);

            Assert.That(oxygen, Is.EqualTo(30f).Within(0.001f));
        }

        [Test]
        public void WhenOnPlatform_ThenTheTankNeverOverfills() =>
            Assert.That(OxygenRule.Step(29.5f, 30f, false, 3f, 1f), Is.EqualTo(30f));

        [Test]
        public void TheShareIsTheAirOverTheTank() {
            Assert.That(OxygenRule.Share(15f, 30f), Is.EqualTo(0.5f).Within(0.0001f));
            Assert.That(OxygenRule.Share(5f, 0f), Is.EqualTo(0f));
        }

        [Test]
        public void OnlyANoAirTankIsEmpty() {
            Assert.That(OxygenRule.IsEmpty(0f), Is.True);
            Assert.That(OxygenRule.IsEmpty(0.01f), Is.False);
        }
    }
}
