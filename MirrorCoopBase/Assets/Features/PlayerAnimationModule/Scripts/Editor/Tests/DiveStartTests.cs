using NUnit.Framework;
using UnityEngine;

namespace Features.PlayerAnimationModule.Editor.Tests {
    // Far from any scene's colliders, so there is no floor ahead.
    public sealed class DiveStartTests {
        private const float Step = 0.02f;
        private static readonly Vector3 Nowhere = new Vector3(0f, 50000f, 0f);
        private static readonly Vector3 Fast = new Vector3(0f, 2f, 8f);

        private readonly DiveSettings _settings = new();
        private DiveStart _start;

        [SetUp]
        public void SetUp() {
            _start = new DiveStart();
            Stand();
        }

        [Test]
        public void WhenFastBodyLeavesFloor_ThenItDivesOnce() {
            Assert.IsTrue(Fly(Fast));
            Assert.IsFalse(Fly(Fast));
        }

        [Test]
        public void WhenSlow_ThenNoDive() =>
            Assert.IsFalse(Fly(new Vector3(0f, 8f, 3f)));

        [Test]
        public void WhenCarriedOff_ThenNoDiveLaterInThatFlight() {
            Assert.IsFalse(Fly(Fast, canDive: false));
            Assert.IsFalse(Fly(Fast));
        }

        [Test]
        public void WhenStoodAgain_ThenItCanDiveAgain() {
            Fly(Fast);
            Stand();
            Assert.IsTrue(Fly(Fast));
        }

        [Test]
        public void WhenInAirTooLong_ThenNoDive() {
            for (float t = 0f; t <= _settings.MaxAirSeconds; t += Step)
                Fly(Vector3.zero);

            Assert.IsFalse(Fly(Fast));
        }

        private void Stand() =>
            _start.Step(false, false, Nowhere, Vector3.zero, _settings, Step);

        private bool Fly(Vector3 velocity, bool canDive = true) =>
            _start.Step(true, canDive, Nowhere, velocity, _settings, Step);
    }
}
