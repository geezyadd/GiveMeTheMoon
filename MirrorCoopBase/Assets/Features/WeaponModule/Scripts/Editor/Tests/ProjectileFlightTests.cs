using Features.WeaponModule.Scripts.Projectiles;
using NUnit.Framework;
using UnityEngine;

namespace Features.WeaponModule.Editor.Tests {
    public sealed class ProjectileFlightTests {
        private const float STEP = 0.02f;
        private const float SPEED = 75f;

        [TestCase(0.5f)]
        [TestCase(4.9f)]
        [TestCase(29.55f)]
        [TestCase(45f)]
        public void ItEndsAtTheChosenDistance(float distance) {
            ProjectileFlight flight = ProjectileFlight.To(distance, SPEED, STEP);

            int wholeSteps = Mathf.FloorToInt(flight.LifetimeSeconds / STEP);
            Assert.AreEqual(distance, flight.Speed * STEP * wholeSteps, 0.001f);
        }

        [TestCase(10f)]
        [TestCase(45f)]
        public void ItsSpeedStaysNearTheDefinitions(float distance) =>
            Assert.AreEqual(SPEED, ProjectileFlight.To(distance, SPEED, STEP).Speed, SPEED * 0.08f);

        [Test]
        public void NoDistanceStillEnds() {
            ProjectileFlight flight = ProjectileFlight.To(0f, SPEED, STEP);

            Assert.AreEqual(0f, flight.Speed);
            Assert.Greater(flight.LifetimeSeconds, 0f);
        }
    }
}
