using NUnit.Framework;
using UnityEngine;

namespace Features.PlaneModule.Editor.Tests {
    public sealed class BoneTurnTests {
        [Test]
        public void SpeedIsTheTurnOverTheTime() {
            Vector3 speed = BoneTurn.Speed(Quaternion.identity, Quaternion.Euler(0f, 5f, 0f), 0.1f);

            Assert.That(speed.y, Is.EqualTo(50f).Within(0.1f));
        }

        [Test]
        public void CarriedTurnBeginsAtTheSpeed() {
            Quaternion carried = BoneTurn.Carried(new Vector3(0f, 100f, 0f), 0.001f, 0.1f, 20f);

            Assert.That(carried.eulerAngles.y, Is.EqualTo(0.1f).Within(0.01f));
        }

        [TestCase(50f, 5f)]
        [TestCase(1000f, 20f)]
        public void CarriedTurnStopsWithinTheLimit(float speed, float degrees) {
            Quaternion carried = BoneTurn.Carried(new Vector3(0f, speed, 0f), 10f, 0.1f, 20f);

            Assert.That(Quaternion.Angle(Quaternion.identity, carried), Is.EqualTo(degrees).Within(0.05f));
        }
    }
}
