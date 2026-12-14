using NUnit.Framework;
using UnityEngine;

namespace Features.PlayerAnimationModule.Editor.Tests {
    public sealed class LocomotionDirectionTests {
        private const float CUTOFF = 0.125f;
        private const float TOLERANCE = 0.0001f;

        [Test]
        public void WhenWalkingAlongFacing_ThenItIsForward() {
            Vector2 local = LocomotionDirection.Local(Vector3.forward, 0f, CUTOFF);

            AssertNear(new Vector2(0f, 1f), local);
        }

        [Test]
        public void WhenFacingIsTurned_ThenWorldWalkIsSeenFromIt() {
            // Facing east (yaw 90): walking north is walking to the left, walking west is walking back.
            AssertNear(new Vector2(-1f, 0f), LocomotionDirection.Local(Vector3.forward, 90f, CUTOFF));
            AssertNear(new Vector2(0f, -1f), LocomotionDirection.Local(Vector3.left, 90f, CUTOFF));
            AssertNear(new Vector2(0f, 1f), LocomotionDirection.Local(Vector3.right, 90f, CUTOFF));
        }

        [Test]
        public void WhenInputIsWeak_ThenItIsStandingStill() {
            Assert.AreEqual(Vector2.zero, LocomotionDirection.Local(Vector3.right * 0.1f, 0f, CUTOFF));
            Assert.AreEqual(Vector2.zero, LocomotionDirection.Local(Vector3.zero, 0f, CUTOFF));
        }

        [Test]
        public void WhenInputIsPartial_ThenLengthKeepsIt() {
            Vector2 local = LocomotionDirection.Local(new Vector3(0.5f, 0.3f, 0f), 0f, CUTOFF);

            AssertNear(new Vector2(0.5f, 0f), local);
        }

        [Test]
        public void WhenSprintingWhileWalking_ThenClipsPlayFaster() {
            Assert.AreEqual(1.6f, LocomotionDirection.PlaybackSpeed(true, true, 1.6f));
            Assert.AreEqual(1f, LocomotionDirection.PlaybackSpeed(false, true, 1.6f));
            Assert.AreEqual(1f, LocomotionDirection.PlaybackSpeed(true, false, 1.6f));
        }

        private static void AssertNear(Vector2 expected, Vector2 actual) {
            Assert.AreEqual(expected.x, actual.x, TOLERANCE);
            Assert.AreEqual(expected.y, actual.y, TOLERANCE);
        }
    }
}
