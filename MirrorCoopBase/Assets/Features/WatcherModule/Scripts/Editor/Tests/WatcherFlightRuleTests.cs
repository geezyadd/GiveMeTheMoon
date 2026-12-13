using Features.WatcherModule.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.WatcherModule.Editor.Tests {
    public sealed class WatcherFlightRuleTests {
        private const float DELTA_TIME = 1f / 60f;
        private const float TURN_RATE_DEGREES = 200f;

        private static readonly WatcherSteeringLimits _limits = new(12f, 14f, TURN_RATE_DEGREES * Mathf.Deg2Rad, 4f, 0f, 8f);
        private static readonly WatcherSteeringLimits _weavingLimits = new(12f, 14f, TURN_RATE_DEGREES * Mathf.Deg2Rad, 4f, 0.35f, 8f);
        private static readonly WatcherFacingLimits _facing = new(5f, 0.4f, 35f, 30f);

        private WatcherFlightRule _rule;

        [SetUp]
        public void SetUp() =>
            _rule = new WatcherFlightRule();

        [Test]
        public void Steer_ANewTargetBehind_TurnsNoFasterThanTheTurnRate() {
            Vector3 velocity = Vector3.forward * 12f;

            Vector3 next = _rule.Steer(velocity, Vector3.back * 50f, false, 0f, _limits, DELTA_TIME);

            Assert.That(Vector3.Angle(velocity, next), Is.LessThanOrEqualTo(TURN_RATE_DEGREES * DELTA_TIME + 0.01f));
        }

        [Test]
        public void Steer_SpeedChangesNoFasterThanTheAcceleration() {
            Vector3 next = _rule.Steer(Vector3.zero, Vector3.forward * 50f, false, 0f, _limits, DELTA_TIME);

            Assert.That(next.magnitude, Is.LessThanOrEqualTo(14f * DELTA_TIME + 0.001f));
        }

        [Test]
        public void Steer_ToAGoal_SettlesOnIt() {
            Vector3 position = new(0f, 0f, -20f);
            Vector3 velocity = Vector3.zero;
            for (int i = 0; i < 60 * 15; i++) {
                velocity = _rule.Steer(velocity, -position, true, 0f, _limits, DELTA_TIME);
                position += velocity * DELTA_TIME;
            }

            Assert.That(position.magnitude, Is.LessThan(0.1f));
            Assert.That(velocity.magnitude, Is.LessThan(0.5f));
        }

        [Test]
        public void Steer_FarAway_WeavesToBothSides() {
            float leftmost = 0f;
            float rightmost = 0f;
            Vector3 velocity = Vector3.forward * 12f;
            for (int i = 0; i < 60 * 4; i++) {
                float phase = i * DELTA_TIME * Mathf.PI * 2f * 0.45f;
                velocity = _rule.Steer(velocity, Vector3.forward * 200f, false, phase, _weavingLimits, DELTA_TIME);
                leftmost = Mathf.Min(leftmost, velocity.x);
                rightmost = Mathf.Max(rightmost, velocity.x);
            }

            Assert.That(leftmost, Is.LessThan(-1f));
            Assert.That(rightmost, Is.GreaterThan(1f));
        }

        [Test]
        public void Face_TurnsTowardTheCourseGradually() {
            Quaternion current = Quaternion.identity;

            Quaternion next = _rule.Face(current, Vector3.right, _facing, DELTA_TIME);

            float turned = Quaternion.Angle(current, next);
            Assert.That(turned, Is.GreaterThan(0f));
            Assert.That(turned, Is.LessThan(30f), "no snap in one frame");
        }

        [Test]
        public void Face_BanksIntoATurn() {
            Quaternion current = Quaternion.identity;
            for (int i = 0; i < 60 * 3; i++) {
                float angle = i * DELTA_TIME * 90f * Mathf.Deg2Rad;
                current = _rule.Face(current, new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)), _facing, DELTA_TIME);
            }

            Vector3 forward = current * Vector3.forward;
            forward.y = 0f;
            Vector3 right = Vector3.Cross(Vector3.up, forward.normalized);
            Assert.That(Vector3.Dot(current * Vector3.up, right), Is.GreaterThan(0.05f), "rolls into a right turn");
        }
    }
}
