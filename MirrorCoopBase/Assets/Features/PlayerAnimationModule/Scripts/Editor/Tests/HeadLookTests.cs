using NUnit.Framework;

namespace Features.PlayerAnimationModule.Editor.Tests {
    public sealed class HeadLookTests {
        private const float STEP_SECONDS = 0.02f;

        private static readonly HeadLookSettings Settings = new() {
            MaxYaw = 45f, MaxUp = 35f, MaxDown = 40f, Seconds = 0.06f, FadeSeconds = 0.2f
        };

        [Test]
        public void WhenThePlayerLooksAside_ThenTheHeadTurnsThere() =>
            Assert.AreEqual(30f, Look(30f, 0f, true, 60).y, 0.1f);

        [Test]
        public void WhenThePlayerLooksUpAndDown_ThenTheHeadFollowsWithinItsLimits() {
            Assert.AreEqual(-20f, Look(0f, -20f, true, 60).x, 0.1f);
            Assert.AreEqual(-35f, Look(0f, -89f, true, 60).x, 0.1f);
            Assert.AreEqual(40f, Look(0f, 89f, true, 60).x, 0.1f);
        }

        [Test]
        public void WhenTheLookIsFarBehindTheBody_ThenTheHeadStopsAtItsLimit() =>
            Assert.AreEqual(-45f, Look(-120f, 0f, true, 60).y, 0.1f);

        [Test]
        public void WhenTheYawIsPastAFullTurn_ThenTheHeadTakesTheShortWay() =>
            Assert.AreEqual(-10f, Look(350f, 0f, true, 60).y, 0.1f);

        [Test]
        public void WhenTheAnimationOwnsTheHead_ThenItIsNotTurned() =>
            Assert.AreEqual(0f, Look(30f, 20f, false, 60).magnitude, 0.001f);

        private static UnityEngine.Vector2 Look(float yaw, float pitch, bool isLooking, int steps) {
            var look = new HeadLook();
            for (int i = 0; i < steps; i++)
                look.Step(yaw, pitch, isLooking, Settings, STEP_SECONDS);

            return look.Shown;
        }
    }
}
