using Features.CharacterMovableModule.Scripts.Landing;
using NUnit.Framework;
using UnityEngine;

namespace Features.CharacterMovableModule.Editor.Tests {
    public sealed class LandedMotionTests {
        private const float STEP_SECONDS = 0.02f;
        private const float BRAKE = 8f;

        private FloorLandingConfiguration _configuration;
        private LandedMotion _landed;

        [SetUp]
        public void SetUp() {
            _configuration = ScriptableObject.CreateInstance<FloorLandingConfiguration>();
            _landed = new LandedMotion(_configuration);
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_configuration);

        [TestCase(1f, FloorLandingEnd.Stand)]
        [TestCase(5f, FloorLandingEnd.Run)]
        [TestCase(8f, FloorLandingEnd.Run)]
        [TestCase(11f, FloorLandingEnd.Slide)]
        public void WhenLandedAtASpeed_ThenItDecidesWhatTheBodyDoes(float speed, FloorLandingEnd expected) =>
            Assert.AreEqual(expected,
                FloorLandingRule.EndAt(speed, _configuration.RunOutMinSpeed, _configuration.SlideMinSpeed));

        [Test]
        public void WhenSlidingWithNoKey_ThenGetsUpWhileStillFastAndRunsUntilItStops() {
            _landed.Begin(FloorLandingEnd.Slide, true);
            float speed = 11f;
            float seconds = 0f;
            while (_landed.Phase == FloorLandingEnd.Slide) {
                speed -= _landed.SlideBraking * STEP_SECONDS;
                _landed.Step(speed, false, true, true, STEP_SECONDS);
                seconds += STEP_SECONDS;
            }

            Assert.AreEqual(_configuration.SlideEndSpeed, speed, 0.4f);
            Assert.AreEqual(0.72f, seconds, 0.06f);
            while (_landed.IsOver == false)
                Step(ref speed, false, speed > 0f);
            Assert.Less(speed, _configuration.RunOutMinSpeed);
        }

        [Test]
        public void WhenThePlayerRunsOnOutOfASlide_ThenGetsUpFirst() {
            _landed.Begin(FloorLandingEnd.Slide, true);
            float seconds = 0f;
            while (_landed.IsOver == false) {
                _landed.Step(8f, true, false, true, STEP_SECONDS);
                seconds += STEP_SECONDS;
            }

            Assert.AreEqual(_configuration.SlideMinSeconds + _configuration.GetUpSeconds, seconds, 0.05f);
        }

        [Test]
        public void WhenThePlayerWalksWhileTheBodyRunsOut_ThenTheLandingIsOverAtOnce() {
            _landed.Begin(FloorLandingEnd.Run, true);
            _landed.Step(8f, false, true, true, STEP_SECONDS);
            Assert.IsFalse(_landed.IsOver);
            _landed.Step(8f, true, true, true, STEP_SECONDS);
            Assert.IsTrue(_landed.IsOver);
        }

        [Test]
        public void WhenOffTheFloor_ThenABumpKeepsTheSlideAndAnEdgeEndsIt() {
            _landed.Begin(FloorLandingEnd.Slide, true);
            _landed.Step(11f, false, true, false, 0.1f);
            _landed.Step(11f, false, true, true, STEP_SECONDS);
            _landed.Step(11f, false, true, false, 0.15f);
            Assert.IsFalse(_landed.IsOver);
            _landed.Step(11f, false, true, false, 0.1f);
            Assert.IsTrue(_landed.IsOver);
        }

        private void Step(ref float speed, bool isWalking, bool isBraking) {
            speed = Mathf.Max(speed - BRAKE * STEP_SECONDS, 0f);
            _landed.Step(speed, isWalking, isBraking, true, STEP_SECONDS);
        }
    }
}
