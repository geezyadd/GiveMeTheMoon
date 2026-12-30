using NUnit.Framework;
using UnityEngine;

namespace Features.CompassModule.Editor.Tests {
    public sealed class CompassRuleTests {
        [TestCase(0f, 0f, 10f, 0f, false)]
        [TestCase(10f, 0f, 10f, 0.5f, false)]
        [TestCase(-10f, 0f, 10f, -0.5f, false)]
        [TestCase(10f, 0f, -10f, 1f, true)]
        [TestCase(-10f, 0f, -10f, -1f, true)]
        public void ATargetStandsWhereThePlayerHasToTurn(float x, float y, float z, float place, bool isAtEnd) {
            CompassMark mark = Mark(new Vector3(x, y, z), 0f);

            Assert.AreEqual(place, mark.Place, 0.001f);
            Assert.AreEqual(isAtEnd, mark.IsAtEnd);
        }

        [Test]
        public void WhenThePlayerTurnsToTheTarget_ThenItIsInTheMiddle() =>
            Assert.AreEqual(0f, Mark(new Vector3(0f, 0f, -10f), 180f).Place, 0.001f);

        [TestCase(1f, CompassHeight.Level)]
        [TestCase(5f, CompassHeight.Above)]
        [TestCase(-5f, CompassHeight.Below)]
        public void AnArrowTellsAHighOrLowTarget(float y, CompassHeight height) =>
            Assert.AreEqual(height, Mark(new Vector3(0f, y, 10f), 0f).Height);

        [Test]
        public void WhenTheTargetIsRightOverhead_ThenItIsInTheMiddle() =>
            Assert.AreEqual(0f, Mark(new Vector3(0.1f, 50f, -0.1f), 0f).Place, 0.001f);

        [Test]
        public void TheDistanceCountsTheHeight() =>
            Assert.AreEqual(50, Mark(new Vector3(0f, 30f, 40f), 0f).Meters);

        [TestCase(0f)]
        [TestCase(60f)]
        [TestCase(-89.9f)]
        [TestCase(89.9f)]
        public void LookingUpOrDownKeepsTheHeading(float pitch) {
            Quaternion view = Quaternion.Euler(pitch, 40f, 0f);

            Assert.AreEqual(40f, CompassRule.Heading(view * Vector3.forward, view * Vector3.right, 0f), 0.1f);
        }

        [Test]
        public void WhenTheViewTellsNoTurn_ThenTheLastHeadingStays() =>
            Assert.AreEqual(25f, CompassRule.Heading(Vector3.up, Vector3.down, 25f));

        private static CompassMark Mark(Vector3 target, float heading) =>
            CompassRule.Mark(new CompassTarget(CompassMarkKind.Shop, target), Vector3.zero, heading, 90f, 15f, new Vector2(70f, 85f));
    }
}
