using Features.CharacterMovableModule.Scripts.Landing;
using NUnit.Framework;
using UnityEngine;

namespace Features.GrappleModule.Editor.Tests {
    // A flight to a rock too short for a somersault is a hop: tucked in from its start, then a landing on the feet.
    public sealed class RockHopTests {
        private const double Hook = 12.5;
        private const float Step = 0.02f;

        private GrappleConfiguration _configuration;
        private RockFlightPlan _plan;

        [SetUp]
        public void SetUp() {
            _configuration = ScriptableObject.CreateInstance<GrappleConfiguration>();
            _plan = new RockFlightPlan();
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_configuration);

        [TestCase(0.05f, false, false)]
        [TestCase(0.3f, false, true)]
        [TestCase(2f, false, false)]
        [TestCase(0.3f, true, false)]
        public void WhenAFlightBegins_ThenOnlyAShortOneToARockIsAHop(float seconds, bool alwaysFlips, bool expected) {
            _plan.Step(Hook, seconds, _configuration, 1f, alwaysFlips);

            Assert.AreEqual(expected, _plan.IsHopOf(Hook));
            Assert.IsFalse(_plan.HasHop && (_plan.HasPose || _plan.HasSomersault));
        }

        [Test]
        public void WhenHopping_ThenTheBodyComesDownWithoutASomersaultAndLands() {
            var landing = new FloorLanding();
            var somersault = new RockSomersault();
            _plan.Step(Hook, 0.3f, _configuration, 1f);

            Fly(somersault, landing, 0.3f, false);
            Assert.IsTrue(landing.IsHopping);
            Assert.AreEqual(1, landing.HopCount);
            Assert.IsFalse(landing.IsFlip || landing.IsSettling);

            Fly(somersault, landing, _configuration.RockHopSettleSeconds * 0.5f, false);
            Assert.IsTrue(landing.IsSettling);
            Assert.Greater(landing.FlipShare, 0f);

            Fly(somersault, landing, 0f, true);
            Assert.IsTrue(landing.IsLanded);
            Assert.IsFalse(landing.IsHopping);
            Assert.AreEqual(1, landing.SettleCount);
        }

        private void Fly(RockSomersault somersault, FloorLanding landing, float secondsLeft, bool isStanding) =>
            somersault.Step(landing, new RockSomersault.Flight(true, isStanding, Hook, secondsLeft, 0f, 0f), _plan,
                _configuration, Step);
    }
}
