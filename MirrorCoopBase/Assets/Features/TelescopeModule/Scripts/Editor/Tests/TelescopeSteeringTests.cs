using Features.TelescopeModule.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.TelescopeModule.Editor.Tests {
    // The mouse turns the telescope until it is guided; then it turns smoothly the short way to the target, stays there
    // whatever the mouse does, and obeys the mouse again once released.
    public sealed class TelescopeSteeringTests {
        private const float TOLERANCE = 0.01f;
        private const float TURN_SECONDS = 1f;

        private TelescopeAim _aim;
        private TelescopeSteering _steering;

        [SetUp]
        public void SetUp() {
            _aim = new TelescopeAim(-40f, 75f);
            _steering = new TelescopeSteering(_aim);
        }

        [Test]
        public void TheMouseTurnsAFreeTelescope() {
            _steering.Advance(new Vector2(10f, 5f), 0.1f);

            AssertAim(10f, 5f);
        }

        [Test]
        public void AGuidedTelescopeTurnsTheShortWayAndStaysWhateverTheMouseDoes() {
            _aim.Set(170f, 0f);
            _steering.Guide(new Vector2(-170f, 20f), TURN_SECONDS);

            _steering.Advance(new Vector2(50f, 50f), TURN_SECONDS * 0.5f);
            AssertAim(180f, 10f);

            _steering.Advance(new Vector2(50f, 50f), TURN_SECONDS);
            _steering.Advance(new Vector2(50f, 50f), TURN_SECONDS);
            AssertAim(-170f, 20f);
        }

        [Test]
        public void AReleasedTelescopeObeysTheMouseFromWhereItIs() {
            _steering.Guide(new Vector2(30f, 20f), TURN_SECONDS);
            _steering.Advance(Vector2.zero, TURN_SECONDS);

            _steering.Release();
            _steering.Advance(new Vector2(-10f, 1f), 0.1f);

            Assert.IsFalse(_steering.IsGuided);
            AssertAim(20f, 21f);
        }

        [Test]
        public void ATurnWithNoTimeIsDoneAtOnce() {
            _steering.Guide(new Vector2(30f, 20f), 0f);

            _steering.Advance(Vector2.zero, 0f);

            AssertAim(30f, 20f);
        }

        private void AssertAim(float yaw, float pitch) {
            Assert.AreEqual(0f, Mathf.DeltaAngle(yaw, _aim.Yaw), TOLERANCE);
            Assert.AreEqual(pitch, _aim.Pitch, TOLERANCE);
        }
    }
}
