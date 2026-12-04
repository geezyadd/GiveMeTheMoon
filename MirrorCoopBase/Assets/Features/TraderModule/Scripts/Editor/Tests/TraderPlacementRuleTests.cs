using Features.TraderModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.TraderModule.Editor.Tests {
    public sealed class TraderPlacementRuleTests {
        private const float TOLERANCE = 0.001f;

        private readonly TraderPlacementRule _rule = new();

        [Test]
        public void WhenPlaced_ThenTheIslandIsAheadAlongTheHeadingAndBelowThePlane() {
            Pose pose = _rule.PlaceAhead(new Vector3(10f, 50f, 0f), Vector3.right, 300f, -14f, 0f);

            Assert.That(Vector3.Distance(pose.position, new Vector3(310f, 36f, 0f)), Is.LessThan(TOLERANCE));
        }

        [Test]
        public void WhenTheShipPitches_ThenOnlyItsGroundHeadingCounts() {
            Pose pose = _rule.PlaceAhead(Vector3.zero, new Vector3(0f, 0.5f, 1f), 300f, -14f, 0f);

            Assert.That(Vector3.Distance(pose.position, new Vector3(0f, -14f, 300f)), Is.LessThan(TOLERANCE));
        }

        [Test]
        public void WhenPlaced_ThenTheIslandTurnsByTheYawOnly() {
            Pose pose = _rule.PlaceAhead(Vector3.zero, Vector3.forward, 300f, -14f, 90f);

            Assert.That(Quaternion.Angle(pose.rotation, Quaternion.Euler(0f, 90f, 0f)), Is.LessThan(TOLERANCE));
        }
    }
}
