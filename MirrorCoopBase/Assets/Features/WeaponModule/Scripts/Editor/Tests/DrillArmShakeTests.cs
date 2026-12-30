using Features.WeaponModule.Scripts.Feel;
using NUnit.Framework;

namespace Features.WeaponModule.Editor.Tests {
    public sealed class DrillArmShakeTests {
        private const float STEP = 0.02f;

        private static DrillArmShake Create() =>
            new(settleSeconds: 0.1f, frequency: 9f, pitchDegrees: 4f, wristDegrees: 6f, reachShare: 0.03f, pushShare: 0.04f);

        [Test]
        public void WhenNotDrilling_ThenTheArmRestsAsUsual() {
            DrillArmShake shake = Create();
            shake.Advance(false, STEP);

            Assert.AreEqual(0f, shake.PitchDegrees);
            Assert.AreEqual(0f, shake.WristDegrees);
            Assert.AreEqual(1f, shake.ReachScale);
        }

        [Test]
        public void WhenDrilling_ThenTheArmLeansInAndJerksWithinItsRange() {
            DrillArmShake shake = Create();
            float lowestPitch = float.MaxValue;
            float highestPitch = float.MinValue;
            float reachSum = 0f;
            const int steps = 200;
            for (int i = 0; i < steps; i++) {
                shake.Advance(true, STEP);
                lowestPitch = UnityEngine.Mathf.Min(lowestPitch, shake.PitchDegrees);
                highestPitch = UnityEngine.Mathf.Max(highestPitch, shake.PitchDegrees);
                Assert.LessOrEqual(UnityEngine.Mathf.Abs(shake.PitchDegrees), 4f + 1e-4f);
                Assert.LessOrEqual(UnityEngine.Mathf.Abs(shake.WristDegrees), 6f + 1e-4f);
                reachSum += shake.ReachScale;
            }

            Assert.AreEqual(1f, shake.Weight);
            Assert.Greater(highestPitch - lowestPitch, 1f, "The arm hardly moved.");
            Assert.Greater(reachSum / steps, 1.02f, "The arm did not lean into the drill.");
        }

        [Test]
        public void WhenDrillingStops_ThenTheShakeSettles() {
            DrillArmShake shake = Create();
            for (int i = 0; i < 20; i++)
                shake.Advance(true, STEP);
            for (int i = 0; i < 10; i++)
                shake.Advance(false, STEP);

            Assert.AreEqual(0f, shake.Weight);
            Assert.AreEqual(1f, shake.ReachScale);
        }
    }
}
