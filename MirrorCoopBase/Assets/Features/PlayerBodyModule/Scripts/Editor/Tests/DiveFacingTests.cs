using NUnit.Framework;

namespace Features.PlayerBodyModule.Editor.Tests {
    public sealed class DiveFacingTests {
        private const float STEP_SECONDS = 0.02f;
        private const float TURN_PER_SECOND = 200f;
        private const float TOLERANCE = 0.01f;

        private readonly DiveFacing _facing = new();

        [Test]
        public void WhenThePlayerLooksRoundInADive_ThenTheBodyKeepsFacingTheWayItJumped() {
            Assert.AreEqual(30f, Step(true, true, 30f, 40f), TOLERANCE);
            Assert.AreEqual(30f, Step(true, true, 30f, 200f), TOLERANCE);
        }

        [Test]
        public void WhenTheDiveIsOver_ThenTheBodyTurnsToTheLookNoFasterThanAllowed() {
            Step(true, true, 30f, 30f);

            Assert.AreEqual(34f, Step(false, true, 30f, 200f), TOLERANCE);
            Assert.AreEqual(38f, Step(false, true, 34f, 200f), TOLERANCE);
        }

        [Test]
        public void WhenTheFlightIsOver_ThenTheBodyFacesWhereItShouldAtOnce() {
            Step(true, true, 30f, 30f);

            Assert.AreEqual(200f, Step(false, false, 30f, 200f), TOLERANCE);
        }

        private float Step(bool isDiving, bool isFlying, float shownYaw, float wantedYaw) =>
            _facing.Step(isDiving, isFlying, shownYaw, wantedYaw, TURN_PER_SECOND, STEP_SECONDS);
    }
}
