using Features.DiveModule.Binding;
using Features.DiveModule.BlackHole;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    // The black hole leads rocks in from every side; the binding bomb's ropes bring near and far rocks in together.
    public sealed class DiveRockPullTests {
        private const float STEP = 0.02f;

        private static readonly Vector3[] _sides = {
            Vector3.up, Vector3.down, Vector3.left, Vector3.right, Vector3.forward, Vector3.back, Vector3.one.normalized
        };

        [TestCaseSource(nameof(_sides))]
        public void WhenARockIsOnAnySide_ThenTheHoleLeadsItInAndRound(Vector3 side) {
            Vector3 velocity = DiveBlackHolePull.VelocityAt(side * 15f, Vector3.zero, 14f, 6f);

            Assert.AreEqual(-14f, Vector3.Dot(velocity, side), 0.01f, "Not pulled in at full speed.");
            Assert.AreEqual(6f, Vector3.ProjectOnPlane(velocity, side).magnitude, 0.01f, "Not swirled.");
        }

        [TestCaseSource(nameof(_sides))]
        public void WhenPulledForTwoSeconds_ThenTheRockIsAtTheCore(Vector3 side) {
            Vector3 offset = side * 17f;
            Vector3 velocity = Vector3.zero;
            for (float t = 0f; t < 2f; t += STEP) {
                velocity = Vector3.Lerp(velocity, DiveBlackHolePull.VelocityAt(offset, velocity, 14f, 6f), 0.1f);
                offset += velocity * STEP;
            }

            Assert.Less(offset.magnitude, 4f);
        }

        [Test]
        public void WhenTugged_ThenTheNearAndTheFarRockArriveTogether() {
            Assert.Less(TugFrom(new Vector3(0f, 13f, 0f)), 1f);
            Assert.Less(TugFrom(new Vector3(4f, 0f, 0f)), 1f);
        }

        [Test]
        public void WhenTheTugStarts_ThenItStartsSoftly() =>
            Assert.Less(DiveBindingTug.VelocityAt(Vector3.up * 14f, Vector3.up * 14f, STEP, 0.4f, 70f).magnitude, 15f);

        private static float TugFrom(Vector3 first) {
            Vector3 offset = first;
            for (float t = 0f; t < 0.4f; t += STEP)
                offset += DiveBindingTug.VelocityAt(first, offset, t, 0.4f, 70f) * STEP;

            return offset.magnitude;
        }
    }
}
