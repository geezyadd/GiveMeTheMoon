using Features.WatcherModule.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.WatcherModule.Editor.Tests {
    public sealed class WatcherPathRuleTests {
        private const float MARGIN = 1.2f;
        private const float CLEARANCE = 4f;
        // Flown in straight steps of at most this, meters.
        private const float STEP = 0.5f;
        private const int MAX_STEPS = 2000;

        // A 4 x 2 x 7 m hull, the deck's surface at y = 0.
        private static readonly WatcherHullObstacle _hull = new(new Vector3(0f, -1f, 0f), new Vector3(2f, 1f, 3.5f));

        private WatcherPathRule _rule;

        [SetUp]
        public void SetUp() =>
            _rule = new WatcherPathRule();

        [Test]
        public void NextWaypoint_InClearSight_IsTheGoal() {
            WatcherWaypoint waypoint = _rule.NextWaypoint(new Vector3(10f, -0.5f, 0f), new Vector3(2.6f, -0.4f, 0f), _hull, MARGIN, CLEARANCE);

            Assert.That(waypoint.IsGoal, Is.True);
        }

        [Test]
        public void NextWaypoint_ToTheFarSide_GoesAroundACorner() {
            WatcherWaypoint waypoint = _rule.NextWaypoint(new Vector3(6f, -0.5f, 0f), new Vector3(-2.6f, -0.4f, 0f), _hull, MARGIN, CLEARANCE);

            Assert.That(waypoint.IsGoal, Is.False);
            Assert.That(Mathf.Abs(waypoint.Point.z), Is.GreaterThan(_hull.HalfExtents.z), "a corner beyond the hull's end");
        }

        [Test]
        public void NextWaypoint_FromUnderTheHull_LeavesSideways() {
            WatcherWaypoint waypoint = _rule.NextWaypoint(new Vector3(0.5f, -4f, 0f), new Vector3(0f, 1f, 0f), _hull, MARGIN, CLEARANCE);

            Assert.That(waypoint.IsGoal, Is.False);
            Assert.That(waypoint.Point.y, Is.EqualTo(-4f).Within(0.001f), "at the same height");
            Assert.That(Mathf.Abs(waypoint.Point.x) > _hull.HalfExtents.x || Mathf.Abs(waypoint.Point.z) > _hull.HalfExtents.z, Is.True);
        }

        [Test]
        public void NextWaypoint_ToTheDeckFromBeside_ClimbsFirst() {
            WatcherWaypoint waypoint = _rule.NextWaypoint(new Vector3(5f, -1f, 0f), new Vector3(0f, 0.9f, 1f), _hull, MARGIN, CLEARANCE);

            Assert.That(waypoint.IsGoal, Is.False);
            Assert.That(waypoint.Point.y, Is.EqualTo(_hull.Top + CLEARANCE).Within(0.001f));
        }

        [TestCase(10f, -0.5f, 0f, -2.6f, -0.4f, 0f, TestName = "From one side to the other")]
        [TestCase(0.5f, -6f, 0.5f, 0f, 0.9f, 1f, TestName = "From under the hull onto the deck")]
        [TestCase(1f, 0.9f, -2f, 2.6f, -0.4f, 3f, TestName = "From the deck down to the rim")]
        [TestCase(-8f, -3f, -9f, 0f, 0.9f, 2f, TestName = "From below and behind onto the deck")]
        [TestCase(0f, 10f, 30f, 0f, -0.4f, -4.1f, TestName = "From high ahead to the stern's rim")]
        public void FlyingTheWaypoints_NeverCrossesTheHull(float fromX, float fromY, float fromZ, float toX, float toY, float toZ) {
            Vector3 position = new(fromX, fromY, fromZ);
            Vector3 goal = new(toX, toY, toZ);

            bool isReached = Fly(ref position, goal);

            Assert.That(isReached, Is.True, "reaches the goal");
        }

        // Straight steps toward each next waypoint; every step is checked against the hull's solid box.
        private bool Fly(ref Vector3 position, Vector3 goal) {
            for (int i = 0; i < MAX_STEPS; i++) {
                WatcherWaypoint waypoint = _rule.NextWaypoint(position, goal, _hull, MARGIN, CLEARANCE);
                Vector3 next = Vector3.MoveTowards(position, waypoint.Point, STEP);
                Assert.That(WatcherPathRule.SegmentHitsBox(position, next, _hull.Center, _hull.HalfExtents), Is.False,
                    $"the step {position} -> {next} crosses the hull");
                position = next;
                if (waypoint.IsGoal && (goal - position).sqrMagnitude < 0.0001f)
                    return true;
            }

            return false;
        }
    }
}
