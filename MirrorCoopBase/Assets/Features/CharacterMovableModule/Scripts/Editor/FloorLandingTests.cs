using Features.CharacterMovableModule.Scripts.Landing;
using NUnit.Framework;
using UnityEngine;

namespace Features.CharacterMovableModule.Editor.Tests {
    public sealed class FloorLandingTests {
        [TestCase(8f, true)]
        [TestCase(20f, true)]
        [TestCase(30f, true)]
        [TestCase(60f, false)]
        [TestCase(100f, false)]
        public void WhenFallingStraightDown_ThenOnlyAFastBodyCannotReachTheFloorInTheUsualSomersault(float speed, bool expected) {
            var configuration = ScriptableObject.CreateInstance<FloorLandingConfiguration>();
            float drop = speed * configuration.ApproachSeconds;
            float seconds = FloorFlip.SecondsTo(drop, speed, configuration.FlipMinSeconds, configuration.FlipMaxSeconds);
            Assert.AreEqual(expected, FloorFlip.CanReach(drop, seconds, configuration.FlipMaxFallSpeed));
            Object.DestroyImmediate(configuration);
        }

        private const float TOLERANCE = 0.01f;
        private const float STEP_SECONDS = 0.02f;

        [Test]
        public void WhenBrakedAtTheAllowedSpeedAllTheWay_ThenTouchesAtTheTouchSpeed() {
            Assert.AreEqual(8f, FloorLandingRule.AllowedSpeed(0f, 8f, 70f), TOLERANCE);
            Assert.Greater(FloorLandingRule.AllowedSpeed(3f, 8f, 70f), 8f);
        }

        [Test]
        public void WhenSlowerThanAllowed_ThenDoesNotBrake() =>
            Assert.AreEqual(Vector3.zero, FloorLandingRule.Brake(Vector3.right * 5f, 8f, 200f, STEP_SECONDS));

        [Test]
        public void WhenFarTooFast_ThenBrakesNoHarderThanTheLimit() =>
            Assert.AreEqual(-4f, FloorLandingRule.Brake(Vector3.right * 25f, 8f, 200f, STEP_SECONDS).x, TOLERANCE);

        [Test]
        public void WhenTheSlideLosesItsSpeedAtOnce_ThenTheBodyGetsUpInsteadOfSlidingOnTheSpot() {
            var configuration = ScriptableObject.CreateInstance<FloorLandingConfiguration>();
            var landed = new LandedMotion(configuration);

            landed.Begin(FloorLandingEnd.Slide, true);
            landed.Step(12f, false, true, true, STEP_SECONDS);
            Assert.AreEqual(FloorLandingEnd.Slide, landed.Phase);

            landed.Step(1f, false, true, true, STEP_SECONDS);
            Assert.AreEqual(FloorLandingEnd.Run, landed.Phase);
            Object.DestroyImmediate(configuration);
        }

        [Test]
        public void WhenTheFloorBehindTheEdgeIsHigher_ThenTheSomersaultEndsOnItAndIsNeverLowered() {
            var flip = new FloorFlip();
            flip.Begin(0.6f, 1.25f);
            flip.RaiseTo(3f);
            flip.RaiseTo(2f);
            Assert.AreEqual(3f, flip.TouchHeight, TOLERANCE);
        }

        [Test]
        public void WhenFlyingASomersault_ThenComesDownToTheTouchHeightAtItsEnd() {
            var flip = new FloorFlip();
            flip.Begin(0.6f, 1.25f);
            float height = 9f;
            while (flip.IsOver == false) {
                height += flip.VerticalSpeed(height, 100f) * STEP_SECONDS;
                flip.Tick(STEP_SECONDS);
            }

            Assert.AreEqual(1.25f, height, 0.1f);
            Assert.AreEqual(1f, flip.Share, TOLERANCE);
        }

        [Test]
        public void WhenASomersaultStartsFromAHeadFirstFlight_ThenGoesOnForwardFromItAndEndsUpright() {
            var turn = new FloorFlipTurn();
            Quaternion headFirst = Quaternion.FromToRotation(Vector3.up, Vector3.forward);
            turn.Begin(headFirst, 30f, 0f);

            Assert.Less(Quaternion.Angle(headFirst * Quaternion.Euler(0f, 30f, 0f), turn.Rotation(0f, false)), 1f);
            Assert.Less((turn.Rotation(0.25f, false) * Vector3.up).y, -0.2f);
            Assert.Less(Quaternion.Angle(Quaternion.identity, turn.Rotation(1f, false)), 1f);
        }

        [Test]
        public void WhenTheClipGoesOverItself_ThenTheClipAloneTurnsTheBody() {
            var turn = new FloorFlipTurn();
            Quaternion headFirst = Quaternion.FromToRotation(Vector3.up, Vector3.forward);
            turn.Begin(headFirst, 0f, 0f);

            for (float share = 0f; share <= 1f; share += 0.1f)
                Assert.Less(Quaternion.Angle(Quaternion.identity, turn.Rotation(share, true)), 1f);
        }
    }
}
