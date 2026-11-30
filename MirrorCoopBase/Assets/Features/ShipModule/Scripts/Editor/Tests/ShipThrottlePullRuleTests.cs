using Features.ShipModule.Scripts.Throttle;
using NUnit.Framework;
using UnityEngine;

namespace Features.ShipModule.Scripts.Editor.Tests {
    // The mouse drags the handle the way it goes as the player sees it, from every side of the lever, also on a turned
    // ship and looking down. The handle goes along +Z here; a positive pull is toward Full.
    public sealed class ShipThrottlePullRuleTests {
        private const float TOLERANCE = 0.001f;
        private const float SHIP_YAW = 130f;
        private const float LOOK_DOWN = 40f;

        private readonly ShipThrottlePullRule _rule = new();

        // Yaw of the view: 0 = behind the lever (it goes away), 180 = in front (it comes closer), 90 / -90 = beside it.
        [TestCase(0f, 0f, 1f)]
        [TestCase(180f, 0f, -1f)]
        [TestCase(90f, -1f, 0f)]
        [TestCase(-90f, 1f, 0f)]
        public void TheMousePullsTheWayTheHandleGoes(float viewYaw, float lookX, float lookY) {
            Vector2 alongTheHandle = new(lookX, lookY);
            Vector2 across = new(-lookY, lookX);

            Assert.AreEqual(1f, Pull(alongTheHandle, viewYaw, 0f, 0f), TOLERANCE);
            Assert.AreEqual(-1f, Pull(-alongTheHandle, viewYaw, 0f, 0f), TOLERANCE);
            Assert.AreEqual(0f, Pull(across, viewYaw, 0f, 0f), TOLERANCE, "The mouse across the handle's way moved it.");
            Assert.AreEqual(1f, Pull(alongTheHandle, viewYaw, LOOK_DOWN, SHIP_YAW), TOLERANCE, "Looking down on a turned ship.");
        }

        [Test]
        public void AtAnAngleBothDirectionsShareThePull() {
            float half = Mathf.Sqrt(0.5f);

            Assert.AreEqual(half, Pull(Vector2.up, 45f, 0f, 0f), TOLERANCE);
            Assert.AreEqual(half, Pull(Vector2.left, 45f, 0f, 0f), TOLERANCE);
            Assert.AreEqual(1f, Pull(new Vector2(-half, half), 45f, 0f, 0f), TOLERANCE);
        }

        [Test]
        public void LookingStraightDownTheMouseUpIsTowardFull() =>
            Assert.AreEqual(1f, _rule.Pull(Vector2.up, Vector3.forward, Vector3.down, Vector3.up), TOLERANCE);

        private float Pull(Vector2 look, float viewYaw, float lookDown, float shipYaw) {
            Quaternion ship = Quaternion.Euler(0f, shipYaw, 0f);
            Vector3 view = ship * Quaternion.Euler(lookDown, viewYaw, 0f) * Vector3.forward;
            return _rule.Pull(look, ship * Vector3.forward, view, ship * Vector3.up);
        }
    }
}
