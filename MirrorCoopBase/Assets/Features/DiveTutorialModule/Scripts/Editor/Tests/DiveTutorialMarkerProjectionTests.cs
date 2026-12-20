using NUnit.Framework;
using UnityEngine;

namespace Features.DiveTutorialModule.Editor.Tests {
    public sealed class DiveTutorialMarkerProjectionTests {
        private const float MARGIN = 100f;

        private static readonly Vector2 _screen = new(1920f, 1080f);

        [Test]
        public void RockInViewIsMarkedOverIt() {
            DiveTutorialMarkerPlacement placement = Place(new Vector3(700f, 400f, 50f), Vector3.forward);

            Assert.IsTrue(placement.IsOnScreen);
            Assert.AreEqual(new Vector2(700f, 400f), placement.ScreenPosition);
        }

        [TestCase(90f, 1820f, -90f)]
        [TestCase(-90f, 100f, 90f)]
        [TestCase(175f, 1820f, -90f)]
        [TestCase(-175f, 100f, 90f)]
        public void RockOutOfViewIsMarkedOnTheSideToTurnTo(float yaw, float expectedX, float expectedArrow) {
            DiveTutorialMarkerPlacement placement = Place(new Vector3(0f, 0f, -1f), Quaternion.Euler(0f, yaw, 0f) * Vector3.forward);

            Assert.IsFalse(placement.IsOnScreen);
            Assert.AreEqual(expectedX, placement.ScreenPosition.x, 0.5f);
            Assert.AreEqual(540f, placement.ScreenPosition.y, 0.5f);
            Assert.AreEqual(expectedArrow, placement.ArrowDegrees, 0.5f);
        }

        [Test]
        public void RockBehindAndAboveIsStillToTheSide() {
            DiveTutorialMarkerPlacement placement = Place(new Vector3(960f, 0f, -1f), Quaternion.Euler(-20f, 178f, 0f) * Vector3.forward);

            Assert.AreEqual(1820f, placement.ScreenPosition.x, 0.5f);
        }

        private static DiveTutorialMarkerPlacement Place(Vector3 screenPoint, Vector3 direction) =>
            DiveTutorialMarkerProjection.Place(screenPoint, Vector3.forward, direction, _screen, MARGIN);
    }
}
