using Features.TentacleModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.TentacleModule.Editor.Tests {
    public sealed class TentacleGrabRuleTests {
        private static readonly Vector3 _center = new(0f, 1f, 2f);
        private static readonly Vector3 _half = new(3f, 1f, 8f);

        [TestCase(1f)]
        [TestCase(-1f)]
        public void TheGrip_IsOnTheChosenSide_AtTheDeckEdge(float side) {
            TentacleGrab grab = TentacleGrabRule.Pick(_center, _half, 2.5f, side, 0.5f, 0.2f, 6f, 5f, 2f);

            Assert.That(grab.GripLocal.x, Is.EqualTo(side * 3f).Within(0.001f));
            Assert.That(grab.GripLocal.y, Is.EqualTo(2.7f).Within(0.001f));
            Assert.That(grab.GripLocal.z, Is.EqualTo(6f).Within(0.001f));
            Assert.That(grab.Side, Is.EqualTo(side));
        }

        [Test]
        public void TheRoot_IsOutsideBelowAndBehindTheGrip() {
            TentacleGrab grab = TentacleGrabRule.Pick(_center, _half, 2f, -1f, 0f, 0f, 6f, 5f, 2f);

            Assert.That(grab.RootLocal.x, Is.LessThan(grab.GripLocal.x));
            Assert.That(grab.RootLocal.y, Is.EqualTo(grab.GripLocal.y - 5f).Within(0.001f));
            Assert.That(grab.RootLocal.z, Is.EqualTo(grab.GripLocal.z - 2f).Within(0.001f));
        }

        [Test]
        public void Along_IsClampedToTheHull() {
            TentacleGrab grab = TentacleGrabRule.Pick(_center, _half, 2f, 1f, 5f, 0f, 6f, 5f, 2f);

            Assert.That(grab.GripLocal.z, Is.EqualTo(10f).Within(0.001f));
        }
    }
}
