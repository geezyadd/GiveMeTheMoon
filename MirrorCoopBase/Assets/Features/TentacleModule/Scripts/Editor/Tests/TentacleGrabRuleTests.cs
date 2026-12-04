using Features.TentacleModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.TentacleModule.Editor.Tests {
    public sealed class TentacleGrabRuleTests {
        [Test]
        public void TheGrip_IsOnTheBow_AtTheDeckEdge() {
            Vector3 grip = TentacleGrabRule.BowGrip(new Vector3(0.5f, 1f, 2f), new Vector3(3f, 1f, 8f), 2.5f, 0.2f);

            Assert.That(grip.x, Is.EqualTo(0.5f).Within(0.001f));
            Assert.That(grip.y, Is.EqualTo(2.7f).Within(0.001f));
            Assert.That(grip.z, Is.EqualTo(10f).Within(0.001f));
        }

        [Test]
        public void StopDistance_IsTheRunUntilTheHoldPlusTheBraking() {
            Assert.That(TentacleGrabRule.StopDistance(10f, 0.5f, 25f), Is.EqualTo(5f + 2f).Within(0.001f));
            Assert.That(TentacleGrabRule.StopDistance(0f, 0.5f, 25f), Is.EqualTo(0f).Within(0.001f));
        }

        [Test]
        public void TheRoot_StandsAheadAndBelowTheGripWhereTheShipStops() {
            Vector3 gripLocal = new(0f, 2f, 10f);
            TentacleGrab grab = TentacleGrabRule.Pick(gripLocal, Vector3.zero, Quaternion.identity, new Vector3(0f, 0f, 10f), 0.5f, 25f, 5f, 4f);

            Assert.That(grab.RootWorld.x, Is.EqualTo(0f).Within(0.001f));
            Assert.That(grab.RootWorld.y, Is.EqualTo(2f - 4f).Within(0.001f));
            Assert.That(grab.RootWorld.z, Is.EqualTo(7f + 10f + 5f).Within(0.001f));
            Assert.That(grab.GripLocal, Is.EqualTo(gripLocal));
        }

        [Test]
        public void TheRoot_StandsUprightFacingTheGripWhereTheShipStops() {
            TentacleGrab grab = TentacleGrabRule.Pick(new Vector3(0f, 0f, 10f), Vector3.zero, Quaternion.identity, Vector3.zero, 0.5f, 25f, 5f, 5f);
            Vector3 facing = grab.RootRotation * Vector3.forward;
            Vector3 up = grab.RootRotation * Vector3.up;

            Assert.That(facing.z, Is.LessThan(-0.99f));
            Assert.That(up.y, Is.GreaterThan(0.99f));
        }

        [Test]
        public void AGrabbersRoot_IsPastTheSideNearestThePlayer_BelowTheDeck_LevelWithThem() {
            Vector3 center = new(0.5f, 1f, 2f);
            Vector3 half = new(3f, 1f, 8f);

            Vector3 right = TentacleGrabRule.SideRoot(new Vector3(2f, 2.5f, 4f), center, half, 2.5f, 0.5f, 5f);
            Vector3 left = TentacleGrabRule.SideRoot(new Vector3(-1f, 2.5f, 30f), center, half, 2.5f, 0.5f, 5f);

            Assert.That(right.x, Is.EqualTo(0.5f + 3f + 0.5f).Within(0.001f));
            Assert.That(right.y, Is.EqualTo(2.5f - 5f).Within(0.001f));
            Assert.That(right.z, Is.EqualTo(4f).Within(0.001f));
            Assert.That(left.x, Is.EqualTo(0.5f - 3f - 0.5f).Within(0.001f));
            Assert.That(left.z, Is.EqualTo(2f + 8f).Within(0.001f));
        }
    }
}
