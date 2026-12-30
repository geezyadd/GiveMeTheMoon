using Features.CharacterMovableModule.Scripts.Drift;
using NUnit.Framework;
using UnityEngine;

namespace Features.CharacterMovableModule.Editor.Tests {
    public sealed class CharacterDriftPushDirectionTests {
        private const float STEP_SECONDS = 0.02f;
        private const float TURN_PER_SECOND = 4f;
        private const float TOLERANCE = 0.001f;

        [Test]
        public void WhenKeyGoesDown_ThenPushGrowsByTheRateEachStep() {
            CharacterDriftPushDirection direction = new CharacterDriftPushDirection();

            Vector3 push = direction.Step(Vector3.right, TURN_PER_SECOND, STEP_SECONDS);

            Assert.AreEqual(TURN_PER_SECOND * STEP_SECONDS, push.x, TOLERANCE);
        }

        [Test]
        public void WhenKeyIsHeldLongEnough_ThenPushReachesItAndStays() {
            CharacterDriftPushDirection direction = new CharacterDriftPushDirection();

            for (int i = 0; i < 50; i++)
                direction.Step(Vector3.right, TURN_PER_SECOND, STEP_SECONDS);

            Assert.AreEqual(1f, direction.Current.x, TOLERANCE);
        }

        [Test]
        public void WhenKeySwapsToTheOtherSide_ThenPushPassesThroughZeroInsteadOfFlipping() {
            CharacterDriftPushDirection direction = new CharacterDriftPushDirection();
            for (int i = 0; i < 50; i++)
                direction.Step(Vector3.right, TURN_PER_SECOND, STEP_SECONDS);

            Vector3 push = direction.Step(Vector3.left, TURN_PER_SECOND, STEP_SECONDS);

            Assert.AreEqual(1f - TURN_PER_SECOND * STEP_SECONDS, push.x, TOLERANCE);
        }

        [Test]
        public void WhenRateIsZero_ThenPushFollowsTheKeysAtOnce() {
            CharacterDriftPushDirection direction = new CharacterDriftPushDirection();

            Vector3 push = direction.Step(Vector3.left, 0f, STEP_SECONDS);

            Assert.AreEqual(Vector3.left, push);
        }

        [Test]
        public void WhenReset_ThenPushStartsFromNone() {
            CharacterDriftPushDirection direction = new CharacterDriftPushDirection();
            direction.Step(Vector3.right, 0f, STEP_SECONDS);

            direction.Reset();

            Assert.AreEqual(Vector3.zero, direction.Current);
        }
    }
}
