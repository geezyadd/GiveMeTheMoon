using NUnit.Framework;

namespace Features.PlayerAnimationModule.Editor.Tests {
    public sealed class LongFlightTests {
        private const float DELAY_SECONDS = 0.6f;
        private const float MIN_SPEED = 6f;
        private const float FAST = 20f;
        private const float STEP_SECONDS = 0.02f;

        [Test]
        public void WhenBodyFliesFastForDelay_ThenFlightIsLong() =>
            Assert.IsTrue(Run(new LongFlight(), FAST, DELAY_SECONDS + STEP_SECONDS));

        [Test]
        public void WhenFlightIsShort_ThenItIsNotLong() =>
            Assert.IsFalse(Run(new LongFlight(), FAST, DELAY_SECONDS * 0.5f));

        [Test]
        public void WhenBodyDriftsSlowly_ThenFlightIsNotLong() =>
            Assert.IsFalse(Run(new LongFlight(), MIN_SPEED * 0.5f, DELAY_SECONDS * 3f));

        [Test]
        public void WhenLandingIsNear_ThenLongFlightEndsAtOnceAndNeedsTheDelayAgain() {
            LongFlight flight = new LongFlight();
            Run(flight, FAST, DELAY_SECONDS * 2f);

            Assert.IsFalse(flight.Step(true, FAST, true, MIN_SPEED, DELAY_SECONDS, STEP_SECONDS));
            Assert.IsFalse(Run(flight, FAST, DELAY_SECONDS * 0.5f));
        }

        [Test]
        public void WhenBodyNoLongerFlies_ThenLongFlightEndsAtOnce() {
            LongFlight flight = new LongFlight();
            Run(flight, FAST, DELAY_SECONDS * 2f);

            Assert.IsFalse(flight.Step(false, FAST, false, MIN_SPEED, DELAY_SECONDS, STEP_SECONDS));
        }

        private static bool Run(LongFlight flight, float speed, float seconds) {
            bool isLong = false;
            for (float time = 0f; time < seconds - 0.0001f; time += STEP_SECONDS)
                isLong = flight.Step(true, speed, false, MIN_SPEED, DELAY_SECONDS, STEP_SECONDS);
            return isLong;
        }
    }
}
