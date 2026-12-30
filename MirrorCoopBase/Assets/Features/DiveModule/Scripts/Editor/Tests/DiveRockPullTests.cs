using Features.DiveModule.BlackHole;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    // The black hole leads rocks in from every side.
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
    }
}
