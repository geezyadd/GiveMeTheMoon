using NUnit.Framework;

namespace Features.PlayerAnimationModule.Editor.Tests {
    public sealed class LongFlightTests {
        private const float LONG = 3f;
        private const float FAST = 20f;
        private const float STEP_SECONDS = 0.02f;

        private static readonly LongFlightLimits Limits = new(1f, 0.45f, 6f, 0.4f);

        [Test]
        public void WhenLongFlightStarts_ThenItIsLongAtOnceEvenWithNoSpeedYet() =>
            Assert.IsTrue(Step(new LongFlight(), LONG, 0f));

        [Test]
        public void WhenFlightIsShort_ThenItIsNotLong() =>
            Assert.IsFalse(Step(new LongFlight(), 0.9f, FAST));

        [Test]
        public void WhenNoFlightIsKnown_ThenItIsNotLong() =>
            Assert.IsFalse(Step(new LongFlight(), 0f, FAST));

        [Test]
        public void WhenLongFlightGoesOn_ThenItLastsUntilTheLandingIsNear() {
            LongFlight flight = new LongFlight();
            Step(flight, LONG, FAST);

            Assert.IsTrue(Step(flight, 0.5f, FAST));
            Assert.IsFalse(Step(flight, 0.4f, FAST));
            Assert.IsFalse(Step(flight, 0.5f, FAST));
        }

        [Test]
        public void WhenBodyNoLongerFlies_ThenLongFlightEndsAtOnce() {
            LongFlight flight = new LongFlight();
            Step(flight, LONG, FAST);

            Assert.IsFalse(flight.Step(false, LONG, FAST, Limits, STEP_SECONDS));
        }

        [Test]
        public void WhenBodyStaysSlowPastTheLaunch_ThenItIsNotLongUntilItSpeedsUp() {
            LongFlight flight = new LongFlight();
            bool isLong = true;
            for (float time = 0f; time < 0.5f; time += STEP_SECONDS)
                isLong = Step(flight, LONG, 1f);

            Assert.IsFalse(isLong);
            Assert.IsTrue(Step(flight, LONG, FAST));
        }

        private static bool Step(LongFlight flight, float secondsLeft, float speed) =>
            flight.Step(true, secondsLeft, speed, Limits, STEP_SECONDS);
    }
}
