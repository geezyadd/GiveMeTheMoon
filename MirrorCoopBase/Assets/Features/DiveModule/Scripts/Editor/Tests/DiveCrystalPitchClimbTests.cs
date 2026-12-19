using NUnit.Framework;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveCrystalPitchClimbTests {
        private const float STEP = 1f;
        private const float MAX = 12f;
        private const float RESET = 2f;

        [Test]
        public void WhenTheFirstCrystalIsCollected_ThenItSoundsAtItsOwnPitch() =>
            Assert.AreEqual(1f, new DiveCrystalPitchClimb().Next(0f, STEP, MAX, RESET), 0.0001f);

        [Test]
        public void WhenCrystalsFollowEachOther_ThenEachSoundsHigherUpToTheLimit() {
            DiveCrystalPitchClimb climb = new();
            float last = climb.Next(0f, STEP, MAX, RESET);
            for (int i = 1; i <= 12; i++) {
                float pitch = climb.Next(i, STEP, MAX, RESET);
                Assert.Greater(pitch, last);
                last = pitch;
            }

            Assert.AreEqual(2f, last, 0.0001f);
            Assert.AreEqual(2f, climb.Next(13f, STEP, MAX, RESET), 0.0001f);
        }

        [Test]
        public void WhenAPauseIsLongerThanTheReset_ThenThePitchStartsOver() {
            DiveCrystalPitchClimb climb = new();
            climb.Next(0f, STEP, MAX, RESET);
            climb.Next(1f, STEP, MAX, RESET);
            Assert.AreEqual(1f, climb.Next(3.5f, STEP, MAX, RESET), 0.0001f);
        }
    }
}
