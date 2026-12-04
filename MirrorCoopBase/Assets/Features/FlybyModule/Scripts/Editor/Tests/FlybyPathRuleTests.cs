using Features.FlybyModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.FlybyModule.Editor.Tests {
    public sealed class FlybyPathRuleTests {
        private const float HALF_LENGTH = 400f;
        private const float SPEED = 50f;
        private const float TOLERANCE = 0.001f;

        private readonly FlybyPathRule _rule = new();

        [Test]
        public void WhenBuilt_ThenTheDurationCoversBothHalvesAtTheSpeed() =>
            Assert.That(_rule.Build(0f, HALF_LENGTH, SPEED, 150f).DurationSeconds, Is.EqualTo(16f).Within(TOLERANCE));

        [TestCase(0f)]
        [TestCase(90f)]
        [TestCase(225f)]
        public void WhenHalfWay_ThenItIsStraightAboveTheShipAtTheCrossingHeight(float courseYaw) {
            FlybyPath path = _rule.Build(courseYaw, HALF_LENGTH, SPEED, 150f);
            Vector3 middle = path.OffsetAt(path.DurationSeconds * 0.5f);

            Assert.That(middle.x, Is.EqualTo(0f).Within(TOLERANCE));
            Assert.That(middle.z, Is.EqualTo(0f).Within(TOLERANCE));
            Assert.That(middle.y, Is.EqualTo(150f).Within(TOLERANCE));
        }

        [Test]
        public void WhenBelow_ThenTheHeightStaysBelowTheWholePass() {
            FlybyPath path = _rule.Build(30f, HALF_LENGTH, SPEED, -150f);

            Assert.That(path.OffsetAt(0f).y, Is.EqualTo(-150f).Within(TOLERANCE));
            Assert.That(path.OffsetAt(path.DurationSeconds).y, Is.EqualTo(-150f).Within(TOLERANCE));
        }

        [Test]
        public void WhenTheCourseIsEast_ThenItComesFromTheWestAndGoesEast() {
            FlybyPath path = _rule.Build(90f, HALF_LENGTH, SPEED, 150f);

            Assert.That(path.OffsetAt(0f).x, Is.EqualTo(-HALF_LENGTH).Within(TOLERANCE));
            Assert.That(path.OffsetAt(path.DurationSeconds).x, Is.EqualTo(HALF_LENGTH).Within(TOLERANCE));
        }

        [Test]
        public void WhenBuilt_ThenItFliesOnTheGroundPlaneAtTheSpeed() {
            FlybyPath path = _rule.Build(137f, HALF_LENGTH, SPEED, 150f);

            Assert.That(path.RelativeVelocity.y, Is.EqualTo(0f).Within(TOLERANCE));
            Assert.That(path.RelativeVelocity.magnitude, Is.EqualTo(SPEED).Within(TOLERANCE));
        }

        [Test]
        public void WhenPastTheDuration_ThenItIsDoneAndStaysAtTheEnd() {
            FlybyPath path = _rule.Build(0f, HALF_LENGTH, SPEED, 150f);

            Assert.That(path.IsDone(path.DurationSeconds + 1f), Is.True);
            Assert.That(path.OffsetAt(path.DurationSeconds + 5f).z, Is.EqualTo(HALF_LENGTH).Within(TOLERANCE));
        }
    }
}
