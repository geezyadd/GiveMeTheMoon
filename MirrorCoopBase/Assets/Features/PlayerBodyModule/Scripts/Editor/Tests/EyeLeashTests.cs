using NUnit.Framework;
using UnityEngine;

namespace Features.PlayerBodyModule.Editor.Tests {
    public sealed class EyeLeashTests {
        private const float STEP_SECONDS = 0.02f;
        private const float FOLLOW_PER_SECOND = 5f;
        private const float LEASH = 0.1f;
        private const float TOLERANCE = 0.0001f;

        [Test]
        public void WhenPointJumpsFar_ThenEyeStaysWithinTheLeash() {
            Vector3 eye = EyeLeash.Step(Vector3.zero, Vector3.right * 10f, FOLLOW_PER_SECOND, LEASH, STEP_SECONDS);

            Assert.LessOrEqual(Vector3.Distance(eye, Vector3.right * 10f), LEASH + TOLERANCE);
        }

        [Test]
        public void WhenPointMovesALittle_ThenEyeClosesOnlyPartOfTheGap() {
            Vector3 point = Vector3.right * 0.05f;

            Vector3 eye = EyeLeash.Step(Vector3.zero, point, FOLLOW_PER_SECOND, LEASH, STEP_SECONDS);

            Assert.Greater(eye.x, 0f);
            Assert.Less(eye.x, point.x);
        }

        [Test]
        public void WhenPointStandsStill_ThenEyeReachesIt() {
            Vector3 point = Vector3.up * 0.05f;
            Vector3 eye = Vector3.zero;

            for (int i = 0; i < 200; i++)
                eye = EyeLeash.Step(eye, point, FOLLOW_PER_SECOND, LEASH, STEP_SECONDS);

            Assert.AreEqual(0f, Vector3.Distance(eye, point), 0.001f);
        }
    }
}
