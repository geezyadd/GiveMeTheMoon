using NUnit.Framework;

namespace Features.GrappleModule.Editor.Tests {
    public sealed class GrappleHopTests {
        private const float HEIGHT = 1.2f;
        private const float BRAKING = 20f;
        private const float STEP_SECONDS = 0.02f;

        [Test]
        public void HopRisesToItsHeightAndHangsThere() {
            GrappleHop hop = new GrappleHop();
            float speed = hop.Begin(HEIGHT, BRAKING);
            float height = 0f;
            for (int i = 0; i < 100; i++) {
                height += speed * STEP_SECONDS;
                speed -= hop.Step(BRAKING, STEP_SECONDS);
            }

            Assert.AreEqual(0f, speed, 0.001f);
            Assert.AreEqual(HEIGHT, height, 0.1f);
        }

        [Test]
        public void HopIsOverAtItsTop() {
            GrappleHop hop = new GrappleHop();
            float speed = hop.Begin(HEIGHT, BRAKING);

            Assert.AreEqual(speed, hop.Step(BRAKING, GrappleHop.Seconds(HEIGHT, BRAKING)), 0.001f);
        }

        [Test]
        public void NoHeightIsNoHop() =>
            Assert.AreEqual(0f, new GrappleHop().Begin(0f, BRAKING));
    }
}
