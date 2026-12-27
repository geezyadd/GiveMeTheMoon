using Features.CameraModule.Scripts;
using NUnit.Framework;
using UnityEngine;

namespace Features.CameraModule.Editor.Tests {
    public sealed class PlayerLookTowardTests {
        [TestCase(0f, 0f)]
        [TestCase(40f, 120f)]
        [TestCase(-70f, -30f)]
        [TestCase(160f, 10f)]
        public void WhenFound_ThenTheLevelLookPointsTheSameWay(float shownPitch, float shownYaw) {
            Vector3 direction = Quaternion.Euler(shownPitch, shownYaw, 0f) * Vector3.forward;
            float yaw = 0f;
            float pitch = 0f;
            PlayerLookToward.Find(direction, ref yaw, ref pitch);

            Assert.Less(Vector3.Distance(direction, Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward), 0.001f);
            Assert.LessOrEqual(Mathf.Abs(pitch), 90f);
        }

        [Test]
        public void WhenItIsStraightUp_ThenTheYawStays() {
            float yaw = 35f;
            float pitch = 0f;
            PlayerLookToward.Find(Vector3.up, ref yaw, ref pitch);

            Assert.AreEqual(35f, yaw);
            Assert.AreEqual(-90f, pitch, 0.01f);
        }
    }
}
