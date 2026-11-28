using Features.PirateModule.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.PirateModule.Editor.Tests {
    public sealed class PirateReturnRuleTests {
        private const float CLEARANCE = 1f;

        // An island 20 x 4 x 20 m around the origin: its top rock at y = 2; the landing spot lower than that.
        private static readonly Bounds Island = new(Vector3.zero, new Vector3(20f, 4f, 20f));
        private static readonly Vector3 Target = new(0f, 1f, 0f);

        private readonly PirateReturnRule _rule = new();

        [Test]
        public void Steer_RockAbove_GoesOutSideways() {
            Vector3 push = _rule.Steer(Island, new Vector3(4f, -6f, 0f), Target, true, true, CLEARANCE);

            Assert.That(push.y, Is.EqualTo(0f));
            Assert.That(push.x, Is.GreaterThan(0.99f));
        }

        [Test]
        public void Steer_BesideBelowTheTop_RisesStraightUp_EvenInsideTheBoundingBox() {
            // Inside the island's box but beside its real rock: no rock above, none below.
            Vector3 push = _rule.Steer(Island, new Vector3(8f, -1f, 0f), Target, false, false, CLEARANCE);

            Assert.That(push, Is.EqualTo(Vector3.up));
        }

        [Test]
        public void Steer_BesideAtCruiseHeight_GoesOverLevel() {
            Vector3 push = _rule.Steer(Island, new Vector3(15f, 3f, 0f), Target, false, false, CLEARANCE);

            Assert.That(push.x, Is.LessThan(-0.99f));
            Assert.That(Mathf.Abs(push.y), Is.LessThan(0.01f));
        }

        [Test]
        public void Steer_OverTheIslandBelowTheTopRock_GoesDownToTheTarget() {
            Vector3 position = new(3f, 1.8f, 0f);

            Vector3 push = _rule.Steer(Island, position, Target, false, true, CLEARANCE);

            Assert.That(Vector3.Dot(push, (Target - position).normalized), Is.GreaterThan(0.999f));
        }

        [Test]
        public void Steer_AtTheTarget_DoesNotPush() {
            Assert.That(_rule.Steer(Island, Target, Target, false, true, CLEARANCE), Is.EqualTo(Vector3.zero));
        }
    }
}
