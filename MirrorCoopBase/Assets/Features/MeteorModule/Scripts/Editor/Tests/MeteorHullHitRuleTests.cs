using Features.MeteorModule.Scripts.Core;
using Features.ShipModule.Scripts.Hull;
using NUnit.Framework;
using UnityEngine;

namespace Features.MeteorModule.Editor.Tests {
    public sealed class MeteorHullHitRuleTests {
        private const float TOLERANCE = 0.001f;

        private static readonly ShipHullBox[] _boxes = { new() { Center = Vector3.zero, HalfExtents = new Vector3(2f, 1f, 4f) } };
        private static readonly Pose _still = new(Vector3.zero, Quaternion.identity);

        [Test]
        public void APathThroughTheHull_HitsAtItsFace() {
            bool isHit = MeteorHullHitRule.TryHit(_boxes, _still, _still, new Vector3(0f, 0f, 20f), new Vector3(0f, 0f, -20f), 0.5f, out Vector3 point);

            Assert.That(isHit, Is.True);
            Assert.That(point.z, Is.EqualTo(4f).Within(TOLERANCE));
        }

        [Test]
        public void APathBesideTheHull_Misses() =>
            Assert.That(MeteorHullHitRule.TryHit(_boxes, _still, _still, new Vector3(10f, 0f, 20f), new Vector3(10f, 0f, -20f), 0.5f, out _), Is.False);

        [Test]
        public void TheMeteorsRadius_Counts() {
            Vector3 from = new(2.8f, 0f, 20f);
            Vector3 to = new(2.8f, 0f, -20f);

            Assert.That(MeteorHullHitRule.TryHit(_boxes, _still, _still, from, to, 0.5f, out _), Is.False);
            Assert.That(MeteorHullHitRule.TryHit(_boxes, _still, _still, from, to, 1f, out _), Is.True);
        }

        [Test]
        public void APathThatStopsShort_Misses() =>
            Assert.That(MeteorHullHitRule.TryHit(_boxes, _still, _still, new Vector3(0f, 0f, 30f), new Vector3(0f, 0f, 10f), 0.5f, out _), Is.False);

        [Test]
        public void AShipFlyingIntoAStillMeteor_Hits() {
            Pose from = new(Vector3.zero, Quaternion.identity);
            Pose to = new(new Vector3(0f, 0f, 10f), Quaternion.identity);
            Vector3 meteor = new(0f, 0f, 8f);

            Assert.That(MeteorHullHitRule.TryHit(_boxes, from, to, meteor, meteor, 0.5f, out _), Is.True);
        }

        [Test]
        public void TheShipsTurn_IsTakenIntoAccount() {
            Pose turned = new(Vector3.zero, Quaternion.Euler(0f, 90f, 0f));
            Vector3 from = new(0f, 0f, 3.5f);
            Vector3 to = new(0f, 0f, 2.6f);

            Assert.That(MeteorHullHitRule.TryHit(_boxes, _still, _still, from, to, 0.1f, out _), Is.True);
            Assert.That(MeteorHullHitRule.TryHit(_boxes, turned, turned, from, to, 0.1f, out _), Is.False);
        }
    }
}
