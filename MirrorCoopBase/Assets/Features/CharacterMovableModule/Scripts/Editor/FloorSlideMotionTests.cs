using Features.CharacterMovableModule.Scripts.Landing;
using NUnit.Framework;
using UnityEngine;

namespace Features.CharacterMovableModule.Editor.Tests {
    public sealed class FloorSlideMotionTests {
        private const float TOLERANCE = 0.01f;

        [TestCase(0f, 0f)]
        [TestCase(0f, 8f)]
        [TestCase(8f, 0f)]
        [TestCase(0f, -8f)]
        public void WhenAnyKeyIsHeld_ThenTheSlideSlowsDownAllTheSame(float wishX, float wishZ) {
            Vector3 next = FloorSlideMotion.Step(Vector3.forward * 11f, new Vector3(wishX, 0f, wishZ), 2f, 0.2f);
            Assert.AreEqual(10.8f, next.magnitude, TOLERANCE);
        }

        [Test]
        public void WhenAKeyPointsAside_ThenTheSlideTurnsTowardItLittleByLittle() {
            Vector3 next = FloorSlideMotion.Step(Vector3.forward * 11f, Vector3.right * 8f, 2f, 0f);
            Assert.AreEqual(2f, Vector3.SignedAngle(Vector3.forward, next, Vector3.up), TOLERANCE);
        }

        [Test]
        public void WhenAKeyPointsBack_ThenTheSlideDoesNotTurnRound() {
            Vector3 next = FloorSlideMotion.Step(Vector3.forward * 11f, Vector3.back * 8f, 2f, 0f);
            Assert.AreEqual(0f, Vector3.Angle(Vector3.forward, next), TOLERANCE);
        }
    }
}
