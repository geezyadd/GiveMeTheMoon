using Features.PirateModule.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.PirateModule.Editor.Tests {
    public sealed class PirateReturnRuleTests {
        private const float CLEARANCE = 1f;
        private const float EDGE_MARGIN = 1.5f;

        // An island 20 x 4 x 20 m around the origin: its top at y = 2.
        private static readonly Bounds Island = new(Vector3.zero, new Vector3(20f, 4f, 20f));
        private static readonly Vector3 Target = new(0f, 4f, 0f);

        private readonly PirateReturnRule _rule = new();

        [Test]
        public void Steer_UnderTheIsland_GoesOutSideways() {
            Vector3 push = _rule.Steer(Island, new Vector3(4f, -6f, 0f), Target, CLEARANCE, EDGE_MARGIN);

            Assert.That(push.y, Is.EqualTo(0f));
            Assert.That(push.x, Is.GreaterThan(0.99f));
        }

        [Test]
        public void Steer_BesideTheIslandBelowItsTop_RisesStraightUp() {
            Vector3 push = _rule.Steer(Island, new Vector3(15f, -6f, 0f), Target, CLEARANCE, EDGE_MARGIN);

            Assert.That(push, Is.EqualTo(Vector3.up));
        }

        [Test]
        public void Steer_AboveTheTop_GoesToTheTarget() {
            Vector3 position = new(15f, 5f, 0f);

            Vector3 push = _rule.Steer(Island, position, Target, CLEARANCE, EDGE_MARGIN);

            Assert.That(Vector3.Dot(push, (Target - position).normalized), Is.GreaterThan(0.999f));
        }

        [Test]
        public void Steer_JustInsideTheEdgeMargin_StillCountsAsUnder() {
            Vector3 push = _rule.Steer(Island, new Vector3(11f, -6f, 0f), Target, CLEARANCE, EDGE_MARGIN);

            Assert.That(push.y, Is.EqualTo(0f));
        }

        [Test]
        public void Steer_AtTheTarget_DoesNotPush() {
            Assert.That(_rule.Steer(Island, Target, Target, CLEARANCE, EDGE_MARGIN), Is.EqualTo(Vector3.zero));
        }
    }
}
