using Features.DiveModule.RopedHole;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    // The roped hole's haul: a rock leaves from rest and arrives on its orbit with the orbit's velocity, without a jump.
    public sealed class DiveHaulPathTests {
        private const float STEP = 0.02f;
        private const float HAUL_SECONDS = 0.45f;

        private static readonly Vector3 _first = new(0f, 5f, 36f);
        private static readonly Vector3 _lastVelocity = new(9f, 0f, 3f);

        [Test]
        public void WhenHauled_ThenTheRockLeavesFromRestAndArrivesOnItsOrbit() {
            Vector3 target = DiveHaulPath.TargetOf(_first, Vector3.up, 8f);

            Assert.AreEqual(8f, target.magnitude, 0.01f);
            Assert.Less((At(target, 0f) - _first).magnitude, 0.001f);
            Assert.Less((At(target, HAUL_SECONDS) - target).magnitude, 0.001f);
            Assert.Less(SpeedAt(target, 0f), 25f);
            Vector3 last = (At(target, HAUL_SECONDS) - At(target, HAUL_SECONDS - 0.001f)) / 0.001f;
            Assert.Less((last - _lastVelocity).magnitude, 1f);
        }

        [Test]
        public void WhenHauled_ThenItNeverFliesOutPastWhereItHung() {
            Vector3 target = DiveHaulPath.TargetOf(_first, Vector3.up, 8f);
            for (float seconds = 0f; seconds <= HAUL_SECONDS; seconds += STEP)
                Assert.LessOrEqual(At(target, seconds).magnitude, _first.magnitude + 0.01f);
        }

        private static float SpeedAt(Vector3 target, float seconds) =>
            (At(target, seconds + STEP) - At(target, seconds)).magnitude / STEP;

        private static Vector3 At(Vector3 target, float seconds) =>
            DiveHaulPath.OffsetAt(_first, target, _lastVelocity, seconds, HAUL_SECONDS);
    }
}
