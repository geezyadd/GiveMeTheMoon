using NUnit.Framework;
using UnityEngine;

namespace Features.GrappleModule.Editor.Tests {
    public sealed class GrappleRopeTests {
        private GrappleConfiguration _configuration;
        private GrappleRope _rope;

        [SetUp]
        public void SetUp() {
            _configuration = ScriptableObject.CreateInstance<GrappleConfiguration>();
            _rope = new GrappleRope(_configuration);
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_configuration);

        [Test]
        public void SlackRopeDoesNotPull() =>
            Assert.AreEqual(0f, _rope.Tension(4f, 5f, 5f, 70f));

        [Test]
        public void StretchedRopePullsByStiffnessOnReducedMass() {
            float expected = 70f * _configuration.Stiffness * 0.5f;
            Assert.AreEqual(expected, _rope.Tension(5.5f, 0f, 5f, 70f), 0.001f);
        }

        [Test]
        public void ShorteningRopeDoesNotPush() =>
            Assert.AreEqual(0f, _rope.Tension(5.01f, -100f, 5f, 70f));

        [Test]
        public void PullIsCapped() =>
            Assert.AreEqual(70f * _configuration.MaxAcceleration, _rope.Tension(500f, 0f, 5f, 70f), 0.001f);

        [Test]
        public void CloseHookKeepsItsLength() =>
            Assert.AreEqual(2f, _rope.LengthAfter(2f, 10d, 25f), 0.001f);

        [Test]
        public void FarHookReelsInAtTheReelSpeed() =>
            Assert.AreEqual(15f, _rope.LengthAfter(40f, 1d, 25f), 0.001f);

        [Test]
        public void FarHookOnAHandleStopsAtItsTowLength() =>
            Assert.AreEqual(10f, _rope.LengthAfter(40f, 100d, 8f, 10f), 0.001f);

        [Test]
        public void HookNearerThanTheTowLengthKeepsItsLength() =>
            Assert.AreEqual(5f, _rope.LengthAfter(5f, 100d, 8f, 10f), 0.001f);

        [Test]
        public void FarHookStopsReelingAtTheReeledLength() =>
            Assert.AreEqual(_configuration.ReeledLength, _rope.LengthAfter(40f, 100d, 25f), 0.001f);

        [Test]
        public void ALongerRopeReelsInFasterAndAnEndlessOneAtThePlainSpeed() {
            float reach = _configuration.ReelSpeed * _configuration.LongestReelSeconds * 2f;
            Assert.AreEqual(_configuration.ReelSpeed * 2f, _rope.ReelSpeedOf(reach), 0.001f);
            Assert.AreEqual(_configuration.ReelSpeed, _rope.ReelSpeedOf(1f), 0.001f);
            Assert.AreEqual(_configuration.ReelSpeed, _rope.ReelSpeedOf(float.PositiveInfinity), 0.001f);
        }

        [Test]
        public void FlightTakesTheReelSpeedUnlessTheBodyIsFaster() {
            Assert.AreEqual(2f, GrappleRope.FlightSeconds(50f, -5f, 25f), 0.001f);
            Assert.AreEqual(1f, GrappleRope.FlightSeconds(50f, 50f, 25f), 0.001f);
        }

        [Test]
        public void LengthNeverBelowMinimum() =>
            Assert.AreEqual(_configuration.MinLength, _rope.LengthAt(0.2f));

        [Test]
        public void FixedPointLeavesWholeMassToPlayer() =>
            Assert.AreEqual(70f, GrappleRope.ReducedMass(70f, 0f));

        [Test]
        public void EqualMassesHalve() =>
            Assert.AreEqual(35f, GrappleRope.ReducedMass(70f, 70f), 0.001f);
    }
}
