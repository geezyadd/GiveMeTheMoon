using Features.TelescopeModule.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.TelescopeModule.Editor.Tests {
    // The yaw wraps round, the pitch stops at its limits, and a direction gives the yaw and pitch that look along it.
    public sealed class TelescopeAimTests {
        private const float TOLERANCE = 0.01f;

        private TelescopeAim _aim;

        [SetUp]
        public void SetUp() =>
            _aim = new TelescopeAim(-40f, 75f);

        [Test]
        public void TheYawWrapsRoundAndThePitchStopsAtItsLimits() {
            _aim.Set(170f, 0f);

            _aim.Turn(new Vector2(20f, 200f));
            Assert.AreEqual(-170f, _aim.Yaw, TOLERANCE);
            Assert.AreEqual(75f, _aim.Pitch, TOLERANCE);

            _aim.Turn(new Vector2(0f, -500f));
            Assert.AreEqual(-40f, _aim.Pitch, TOLERANCE);
        }

        [TestCase(0f, 0f)]
        [TestCase(90f, 20f)]
        [TestCase(-135f, -13f)]
        public void ADirectionGivesTheAimThatLooksAlongIt(float yaw, float pitch) {
            Vector3 direction = Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(-pitch, 0f, 0f) * Vector3.forward;

            Vector2 aim = TelescopeAim.FromDirection(direction * 3f);

            Assert.AreEqual(yaw, aim.x, TOLERANCE);
            Assert.AreEqual(pitch, aim.y, TOLERANCE);
        }
    }
}
