using Features.CameraModule.Scripts;
using NUnit.Framework;
using UnityEngine;

namespace Features.CameraModule.Editor.Tests {
    public sealed class OverTheTopLookTests {
        [Test]
        public void WhenPulledUpAllTheWay_ThenTheViewComesRoundToWhereItBegan() {
            float yaw = 30f;
            float pitch = 0f;
            Quaternion last = Quaternion.Euler(pitch, yaw, 0f);
            for (int i = 0; i < 72; i++) {
                OverTheTopLook.Turn(0f, -5f, ref yaw, ref pitch);
                Quaternion next = Quaternion.Euler(pitch, yaw, 0f);
                Assert.AreEqual(5f, Quaternion.Angle(last, next), 0.1f);
                last = next;
            }

            Assert.AreEqual(0f, Quaternion.Angle(last, Quaternion.Euler(0f, 30f, 0f)), 0.1f);
        }

        [TestCase(0f)]
        [TestCase(-170f)]
        [TestCase(170f)]
        public void WhenTheMouseGoesRight_ThenTheViewGoesToItsOwnRight(float pitch) {
            float yaw = 0f;
            Quaternion before = Quaternion.Euler(pitch, yaw, 0f);
            OverTheTopLook.Turn(5f, 0f, ref yaw, ref pitch);
            Assert.Greater(Vector3.Dot(before * Vector3.right, Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward), 0f);
        }
    }
}
