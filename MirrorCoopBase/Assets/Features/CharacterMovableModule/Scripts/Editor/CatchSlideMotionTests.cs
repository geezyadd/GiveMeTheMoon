using Features.CharacterMovableModule.Scripts;
using NUnit.Framework;
using UnityEngine;

namespace Features.CharacterMovableModule.Editor.Tests {
    public sealed class CatchSlideMotionTests {
        private const float STEP_SECONDS = 0.02f;
        private const float SLIDE_DECELERATION = 8f;
        private const float WALK_ACCELERATION = 40f;
        private const float WALK_SPEED = 5f;
        private const float CAUGHT_SPEED = 6f;
        private const float TOLERANCE = 0.01f;

        [Test]
        public void WhenNoKeyIsPressed_ThenCaughtSpeedSlidesToAStopInAboutThreeQuartersOfASecondAndTwoMeters() {
            Vector3 velocity = new Vector3(CAUGHT_SPEED, 0f, 0f);
            float seconds = 0f;
            float distance = 0f;
            while (velocity.sqrMagnitude > 0f && seconds < 5f) {
                velocity = Step(velocity, Vector3.zero);
                distance += velocity.x * STEP_SECONDS;
                seconds += STEP_SECONDS;
            }

            Assert.AreEqual(CAUGHT_SPEED / SLIDE_DECELERATION, seconds, STEP_SECONDS + TOLERANCE);
            Assert.AreEqual(CAUGHT_SPEED * CAUGHT_SPEED / (2f * SLIDE_DECELERATION), distance, 0.1f);
        }

        [Test]
        public void WhenKeyPointsAlongTheSlide_ThenSpeedAboveTheWalkIsBrakedSoftly() {
            Vector3 velocity = new Vector3(CAUGHT_SPEED, 0f, 0f);
            Vector3 desired = new Vector3(WALK_SPEED, 0f, 0f);

            velocity = Step(velocity, desired);

            Assert.AreEqual(CAUGHT_SPEED - SLIDE_DECELERATION * STEP_SECONDS, velocity.x, TOLERANCE);
        }

        [Test]
        public void WhenKeyPointsAlongTheSlideLongEnough_ThenBodyEndsAtWalkSpeed() {
            Vector3 velocity = new Vector3(CAUGHT_SPEED, 0f, 0f);
            Vector3 desired = new Vector3(WALK_SPEED, 0f, 0f);
            for (int i = 0; i < 50; i++)
                velocity = Step(velocity, desired);

            Assert.AreEqual(desired.x, velocity.x, TOLERANCE);
            Assert.IsFalse(CatchSlideMotion.HasExcess(velocity, desired));
        }

        [Test]
        public void WhenKeyPointsSideways_ThenWalkAcceleratesAsUsualAndSlideFadesSoftly() {
            Vector3 velocity = new Vector3(CAUGHT_SPEED, 0f, 0f);
            Vector3 desired = new Vector3(0f, 0f, WALK_SPEED);

            velocity = Step(velocity, desired);

            Assert.AreEqual(WALK_ACCELERATION * STEP_SECONDS, velocity.z, TOLERANCE);
            Assert.AreEqual(CAUGHT_SPEED - SLIDE_DECELERATION * STEP_SECONDS, velocity.x, TOLERANCE);
        }

        [Test]
        public void WhenBodyIsSlowerThanTheWish_ThenStepIsTheWalksOwn() {
            Vector3 velocity = new Vector3(2f, 0f, 0f);
            Vector3 desired = new Vector3(WALK_SPEED, 0f, 0f);

            Vector3 walk = Vector3.MoveTowards(velocity, desired, WALK_ACCELERATION * STEP_SECONDS);

            Assert.AreEqual(walk.x, Step(velocity, desired).x, TOLERANCE);
            Assert.IsFalse(CatchSlideMotion.HasExcess(velocity, desired));
        }

        [Test]
        public void WhenKeyPointsAgainstTheSlide_ThenThereIsNoExcessAndTheWalkTurnsBack() {
            Vector3 velocity = new Vector3(CAUGHT_SPEED, 0f, 0f);
            Vector3 desired = new Vector3(-WALK_SPEED, 0f, 0f);

            Assert.IsFalse(CatchSlideMotion.HasExcess(velocity, desired));
            Assert.AreEqual(CAUGHT_SPEED - WALK_ACCELERATION * STEP_SECONDS, Step(velocity, desired).x, TOLERANCE);
        }

        [Test]
        public void WhenNoKeyIsPressed_ThenAnyMoveIsExcess() {
            Assert.IsTrue(CatchSlideMotion.HasExcess(new Vector3(0.5f, 0f, 0f), Vector3.zero));
            Assert.IsFalse(CatchSlideMotion.HasExcess(Vector3.zero, Vector3.zero));
        }

        private static Vector3 Step(Vector3 velocity, Vector3 desired) =>
            CatchSlideMotion.Step(velocity, desired, WALK_ACCELERATION * STEP_SECONDS, SLIDE_DECELERATION * STEP_SECONDS);
    }
}
