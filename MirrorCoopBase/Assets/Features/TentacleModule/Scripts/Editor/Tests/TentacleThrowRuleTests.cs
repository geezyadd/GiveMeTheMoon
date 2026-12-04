using Features.TentacleModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.TentacleModule.Editor.Tests {
    public sealed class TentacleThrowRuleTests {
        private const float GRAVITY = 9.81f;

        [TestCase(0f, 3f, -12f, 0.5f, 0f, 8f)]
        [TestCase(0f, 0.5f, 0f, 0f, 4f, 10f)]
        [TestCase(2f, 6f, -3f, -1f, 0f, 9f)]
        public void TheLob_LandsOnTheThrowPoint(float sx, float sy, float sz, float tx, float ty, float tz) {
            Vector3 start = new(sx, sy, sz);
            Vector3 target = new(tx, ty, tz);
            Vector3 velocity = TentacleThrowRule.LobVelocity(start, target, 2.5f, GRAVITY);
            float seconds = TentacleThrowRule.FlightSeconds(start, target, 2.5f, GRAVITY);
            Vector3 landed = start + velocity * seconds + Vector3.down * (0.5f * GRAVITY * seconds * seconds);

            Assert.That(Vector3.Distance(landed, target), Is.LessThan(0.01f));
        }

        [Test]
        public void TheLob_TopsOutAboveTheHigherEnd() {
            Vector3 start = new(0f, 3f, 0f);
            Vector3 velocity = TentacleThrowRule.LobVelocity(start, new Vector3(0f, 1f, 10f), 2.5f, GRAVITY);
            float apex = start.y + velocity.y * velocity.y / (2f * GRAVITY);

            Assert.That(apex, Is.EqualTo(5.5f).Within(0.01f));
        }
    }
}
