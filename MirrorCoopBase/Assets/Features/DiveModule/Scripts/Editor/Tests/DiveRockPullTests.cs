using Features.DiveModule.Binding;
using Features.DiveModule.BlackHole;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    // The black hole leads rocks in from every side; the binding bomb's ropes bring near and far rocks in together.
    public sealed class DiveRockPullTests {
        private const float STEP = 0.02f;
        private const float SIZE = 2.5f;
        private const float REACH = 18f;
        private const float CORE = 4.25f;
        // The velocity's change in a physics step, m/s: going round the small circle needs about 0.7.
        private const float MAX_STEP_CHANGE = 1.2f;

        private static readonly Vector3[] _sides = {
            Vector3.up, Vector3.down, Vector3.left, Vector3.right, Vector3.forward, Vector3.back, Vector3.one.normalized
        };

        [TestCaseSource(nameof(_sides))]
        public void WhenHeldByTheHole_ThenTheRockGoesRoundInTheCoreWithNoJerk(Vector3 side) {
            DiveBlackHoleSwirl swirl = new();
            Vector3 offset = side * 17f;
            Vector3 axis = swirl.OrbitAxis(offset, Vector3.up, new Vector3(0.3f, -0.8f, 0.5f));
            Vector3 last = Vector3.zero;
            float turned = 0f;
            for (float t = 0f; t < 3f; t += STEP) {
                axis = DiveBlackHoleSwirl.KeptAcross(axis, offset);
                Vector3 velocity = Vector3.Lerp(Vector3.zero, swirl.VelocityAt(offset, axis, SIZE, REACH, CORE), swirl.HoldAt(t));
                Assert.Less((velocity - last).magnitude, MAX_STEP_CHANGE, $"A jerk at {t:F2} s.");
                Vector3 next = offset + velocity * STEP;
                turned += Vector3.Angle(offset, next);
                offset = next;
                last = velocity;
            }

            Assert.Less(offset.magnitude, CORE + 0.5f, "Not at the core.");
            Assert.Greater(offset.magnitude, 1f, "Fell through the middle.");
            Assert.Greater(turned, 180f, "Did not go round.");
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
