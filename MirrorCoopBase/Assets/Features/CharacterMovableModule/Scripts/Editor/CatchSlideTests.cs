using Features.CharacterMovableModule.Scripts;
using NUnit.Framework;

namespace Features.CharacterMovableModule.Editor.Tests {
    public sealed class CatchSlideTests {
        private const float DECELERATION = 8f;
        private const float MAX_SECONDS = 1f;

        [Test]
        public void WhenNothingWasCaught_ThenNoStepSlides() {
            CatchSlide slide = new CatchSlide();

            Assert.IsFalse(slide.Step(0f, true, true));
        }

        [Test]
        public void WhenCaughtBodyIsStillInTheAir_ThenItDoesNotSlideAndItsTimeWaitsForTheDeck() {
            CatchSlide slide = Armed();

            Assert.IsFalse(slide.Step(0f, false, true));
            Assert.IsFalse(slide.Step(5f, false, true));
            Assert.IsTrue(slide.Step(5.5f, true, true));
            Assert.IsTrue(slide.Step(6.4f, true, true));
            Assert.AreEqual(DECELERATION, slide.Deceleration);
        }

        [Test]
        public void WhenSlideTimeIsOver_ThenWalkBrakeIsBackForGood() {
            CatchSlide slide = Armed();

            Assert.IsTrue(slide.Step(0f, true, true));
            Assert.IsFalse(slide.Step(MAX_SECONDS, true, true));
            Assert.IsFalse(slide.Step(MAX_SECONDS + 0.1f, true, true));
        }

        [Test]
        public void WhenNoSpeedIsAboveTheWalk_ThenSlideEndsAtOnce() {
            CatchSlide slide = Armed();

            Assert.IsFalse(slide.Step(0f, true, false));
            Assert.IsFalse(slide.Step(0.1f, true, true));
        }

        [Test]
        public void WhenSlidingBodyJumps_ThenItKeepsSlidingInTheAir() {
            CatchSlide slide = Armed();

            Assert.IsTrue(slide.Step(0f, true, true));
            Assert.IsTrue(slide.Step(0.5f, false, true));
        }

        [Test]
        public void WhenBodyDriftsAgainBeforeLanding_ThenOldCatchDoesNotSlide() {
            CatchSlide slide = Armed();

            slide.Cancel();

            Assert.IsFalse(slide.Step(0f, true, true));
        }

        [Test]
        public void WhenTheOwnerSlides_ThenTheCopySlidesOnceOnTheGroundAndSaysSo() {
            CatchSlide slide = new CatchSlide();

            slide.Follow(true, DECELERATION, MAX_SECONDS);

            Assert.IsFalse(slide.Step(0f, false, true));
            Assert.IsFalse(slide.IsSliding);
            Assert.IsTrue(slide.Step(0.1f, true, true));
            Assert.IsTrue(slide.IsSliding);
            Assert.AreEqual(DECELERATION, slide.Deceleration);
        }

        [Test]
        public void WhenTheOwnerStopsSliding_ThenTheCopyStopsAtOnce() {
            CatchSlide slide = new CatchSlide();
            slide.Follow(true, DECELERATION, MAX_SECONDS);
            Assert.IsTrue(slide.Step(0f, true, true));

            slide.Follow(false, DECELERATION, MAX_SECONDS);

            Assert.IsFalse(slide.IsSliding);
            Assert.IsFalse(slide.Step(0.1f, true, true));
        }

        [Test]
        public void WhenTheOwnerStillSlides_ThenFollowDoesNotRestartTheCopysTime() {
            CatchSlide slide = new CatchSlide();
            slide.Follow(true, DECELERATION, MAX_SECONDS);
            Assert.IsTrue(slide.Step(0f, true, true));

            slide.Follow(true, DECELERATION, MAX_SECONDS);

            Assert.IsFalse(slide.Step(MAX_SECONDS, true, true));
        }

        private static CatchSlide Armed() {
            CatchSlide slide = new CatchSlide();
            slide.Arm(DECELERATION, MAX_SECONDS);
            return slide;
        }

        [Test]
        public void WhenThePlayerTakesTheSlideOver_ThenItBrakesHarderAndDoesNotComeBackOnRelease() {
            var slide = new CatchSlide();
            slide.Arm(8f, 2.5f, 20f);
            slide.SetWalking(false);
            Assert.IsTrue(slide.Step(0f, true, true));
            Assert.AreEqual(8f, slide.Deceleration);

            slide.SetWalking(true);
            Assert.IsTrue(slide.Step(0.02f, true, true));
            Assert.AreEqual(20f, slide.Deceleration);

            slide.SetWalking(false);
            Assert.IsFalse(slide.Step(0.04f, true, true));
        }

        [Test]
        public void WhenTheSlideIsNotThePlayersToTake_ThenTheKeysDoNotEndIt() {
            var slide = new CatchSlide();
            slide.Arm(8f, 1f);
            slide.SetWalking(true);
            slide.SetWalking(false);
            Assert.IsTrue(slide.Step(0f, true, true));
            Assert.AreEqual(8f, slide.Deceleration);
        }
    }
}
