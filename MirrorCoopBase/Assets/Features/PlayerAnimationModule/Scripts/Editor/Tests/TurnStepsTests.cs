using NUnit.Framework;
using UnityEngine;

namespace Features.PlayerAnimationModule.Editor.Tests {
    public sealed class TurnStepsTests {
        private const float STEP_SECONDS = 0.02f;

        private static readonly TurnStepSettings SETTINGS = new() {
            StepDegrees = 25f,
            MaxBehindDegrees = 50f,
            MaxAheadDegrees = 25f,
            LiftMeters = 0.16f,
            SlowStepSeconds = 0.28f,
            FastStepSeconds = 0.13f,
            FastTurnDegreesPerSecond = 360f,
            RestSeconds = 0.2f,
            RestDegrees = 15f,
            AlikeDegrees = 8f
        };

        [Test]
        public void WhenTheBodyTurnsALittle_ThenTheFeetStayOnTheirPlace() {
            var steps = new TurnSteps();
            steps.Step(10f, true, SETTINGS, STEP_SECONDS);

            Assert.AreEqual(-10f, steps.GetDegrees(TurnSteps.Left), 0.01f);
            Assert.AreEqual(-10f, steps.GetDegrees(TurnSteps.Right), 0.01f);
        }

        [TestCase(90f, TurnSteps.Right)]
        [TestCase(-90f, TurnSteps.Left)]
        public void WhenTheBodyTurnsOn_ThenTheFootOfThatSideStepsFirst(float degreesPerSecond, int first) {
            var steps = new TurnSteps();
            for (int i = 0; i < 100 && steps.GetLift(TurnSteps.Left) + steps.GetLift(TurnSteps.Right) <= 0f; i++)
                steps.Step(degreesPerSecond * STEP_SECONDS, true, SETTINGS, STEP_SECONDS);

            Assert.Greater(steps.GetLift(first), 0f);
        }

        [Test]
        public void WhenTheFeetRestUnevenly_ThenTheFootOfThatSideStillStepsFirst() {
            TurnSteps steps = Turn(-90f);
            Run(steps, true, 75);
            while (steps.GetLift(TurnSteps.Left) + steps.GetLift(TurnSteps.Right) <= 0f)
                steps.Step(90f * STEP_SECONDS, true, SETTINGS, STEP_SECONDS);

            Assert.Greater(steps.GetLift(TurnSteps.Right), 0f);
        }

        [TestCase(45f)]
        [TestCase(-180f)]
        [TestCase(720f)]
        public void WhenTheBodyKeepsTurning_ThenBothFeetStepOneAtATime(float degreesPerSecond) {
            var steps = new TurnSteps();
            bool hasLeftStepped = false;
            bool hasRightStepped = false;
            for (int i = 0; i < 150; i++) {
                steps.Step(degreesPerSecond * STEP_SECONDS, true, SETTINGS, STEP_SECONDS);
                bool isLeftUp = steps.GetLift(TurnSteps.Left) > 0f;
                bool isRightUp = steps.GetLift(TurnSteps.Right) > 0f;
                Assert.IsFalse(isLeftUp && isRightUp);
                Assert.LessOrEqual(Mathf.Abs(steps.GetDegrees(TurnSteps.Left)), SETTINGS.MaxBehindDegrees);
                hasLeftStepped |= isLeftUp;
                hasRightStepped |= isRightUp;
            }

            Assert.IsTrue(hasLeftStepped && hasRightStepped);
        }

        [Test]
        public void WhenTheTurnIsOver_ThenTheFeetComeBackUnderTheBody() {
            TurnSteps steps = Turn(90f);
            Run(steps, true, 75);

            Assert.LessOrEqual(Mathf.Abs(steps.GetDegrees(TurnSteps.Left)), SETTINGS.RestDegrees);
            Assert.LessOrEqual(Mathf.Abs(steps.GetDegrees(TurnSteps.Right)), SETTINGS.RestDegrees);
        }

        [TestCase(6f)]
        [TestCase(-14f)]
        public void WhenALittleTurnIsOver_ThenTheFeetDoNotStepAfterIt(float degrees) {
            var steps = new TurnSteps();
            steps.Step(degrees, true, SETTINGS, STEP_SECONDS);
            for (int i = 0; i < 100; i++) {
                steps.Step(0f, true, SETTINGS, STEP_SECONDS);
                Assert.AreEqual(0f, steps.GetLift(TurnSteps.Left) + steps.GetLift(TurnSteps.Right));
            }
        }

        [Test]
        public void WhenTheBodyWalks_ThenTheFeetAreLetGo() {
            TurnSteps steps = Turn(90f);
            Run(steps, false, 30);

            Assert.AreEqual(0f, steps.GetDegrees(TurnSteps.Left), 0.1f);
            Assert.AreEqual(0f, steps.GetLift(TurnSteps.Left) + steps.GetLift(TurnSteps.Right));
        }

        private static TurnSteps Turn(float degreesPerSecond) {
            var steps = new TurnSteps();
            for (int i = 0; i < 50; i++)
                steps.Step(degreesPerSecond * STEP_SECONDS, true, SETTINGS, STEP_SECONDS);

            return steps;
        }

        private static void Run(TurnSteps steps, bool isStanding, int count) {
            for (int i = 0; i < count; i++)
                steps.Step(0f, isStanding, SETTINGS, STEP_SECONDS);
        }
    }
}
