using NUnit.Framework;

namespace Features.GrappleModule.Editor.Tests {
    public sealed class GrappleLandingImpactTests {
        private const float MIN_SPEED = 8f;
        private const float TOUCH = 1f;
        private const float NEAR = 3f;

        private readonly GrappleLandingImpact _impact = new();

        [SetUp]
        public void SetUp() =>
            _impact.Reset();

        [Test]
        public void FastBodyLandsOnceAtItsSpot() {
            Assert.IsFalse(Step(10f, 25f));
            Assert.IsTrue(Step(0.8f, 20f));
            Assert.IsFalse(Step(0.5f, 3f));
        }

        [Test]
        public void FastBodyStoppedByTheRockNearItsSpotHasLanded() {
            Step(10f, 25f);

            Assert.IsTrue(Step(2f, 5f));
        }

        [Test]
        public void SlowBodyDoesNotLandHard() {
            Step(2f, 4f);

            Assert.IsFalse(Step(0.5f, 4f));
        }

        [Test]
        public void FastBodySlowedFarFromTheRockHasNotLanded() {
            Step(20f, 25f);

            Assert.IsFalse(Step(10f, 2f));
        }

        private bool Step(float distance, float closingSpeed) =>
            _impact.Step(distance, closingSpeed, MIN_SPEED, TOUCH, NEAR);
    }
}
