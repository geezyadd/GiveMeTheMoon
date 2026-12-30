using NUnit.Framework;
using UnityEngine;

namespace Features.GrappleModule.Editor.Tests {
    public sealed class RockPushOffTests {
        private const float SPEED = 6f;

        [Test]
        public void WhenTheBodyStands_ThenItLeavesAtThePushSpeed() =>
            Assert.AreEqual(SPEED, LeavingSpeed(Vector3.zero), 0.001f);

        [Test]
        public void WhenTheBodyStillComesIn_ThenItLeavesAtThePushSpeedToo() =>
            Assert.AreEqual(SPEED, LeavingSpeed(new Vector3(3f, -10f, 0f)), 0.001f);

        [Test]
        public void WhenTheBodyAlreadyLeaves_ThenItsSpeedIsKept() =>
            Assert.AreEqual(SPEED + 2f, LeavingSpeed(Vector3.up * 2f), 0.001f);

        private static float LeavingSpeed(Vector3 velocity) =>
            Vector3.Dot(velocity + RockPushOff.VelocityChange(velocity, Vector3.up, SPEED), Vector3.up);
    }
}
