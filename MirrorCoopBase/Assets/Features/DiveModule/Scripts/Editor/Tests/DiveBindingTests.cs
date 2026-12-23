using Features.DiveModule.Binding;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    // The binding bomb: near and far rocks strike each other at the same moment at full speed, touching and not inside
    // each other; its ropes bend with both ends in place.
    public sealed class DiveBindingTests {
        private const float STEP = 0.02f;
        private const float TUG_SECONDS = 0.2f;
        private const float MAX_SPEED = 160f;

        [TestCase(4f)]
        [TestCase(13f)]
        public void WhenTugged_ThenTheRockIsAtItsPlaceAtTheBlow(float distance) {
            Vector3 first = Vector3.up * distance;
            Vector3 target = Vector3.up * 1.5f;
            Vector3 offset = first;
            float lastSpeed = 0f;
            for (int i = 0; i < Mathf.RoundToInt(TUG_SECONDS / STEP); i++) {
                Vector3 velocity = DiveBindingTug.VelocityAt(first, target, offset, i * STEP, STEP, TUG_SECONDS, MAX_SPEED);
                Assert.Greater(velocity.magnitude, lastSpeed, "The jerk slowed down.");
                lastSpeed = velocity.magnitude;
                offset += velocity * STEP;
            }

            Assert.Less((offset - target).magnitude, 0.05f);
        }

        [Test]
        public void WhenRocksAreHuddled_ThenTheyTouchAndAreNotInsideEachOther() {
            Vector3[] offsets = {
                new(0f, 9f, 0f), new(1f, 12f, 0f), new(-7f, 0f, 2f), new(5f, -3f, 6f), new(0f, 0f, 0f), new(-6f, 1f, 3f)
            };
            float[] radii = { 1f, 2f, 1.5f, 0.8f, 0.6f, 1.2f };
            Vector3[] targets = DiveBindingHuddle.Targets(offsets, radii, 0.4f);
            for (int i = 0; i < targets.Length; i++)
                for (int j = 0; j < i; j++)
                    Assert.GreaterOrEqual(Vector3.Distance(targets[i], targets[j]), radii[i] + radii[j] - 0.01f, $"{i} in {j}.");
        }

        [Test]
        public void WhenTheRopeBends_ThenItsEndsStayInPlace() {
            Vector3 end = new(3f, 4f, 5f);
            Vector3 aside = DiveBindingRopeShape.AsideOf(end, Vector3.up);
            Assert.Less(PointAt(0f, end, aside).magnitude, 0.001f);
            Assert.Less((PointAt(1f, end, aside) - end).magnitude, 0.001f);
            Assert.Greater((PointAt(0.5f, end, aside) - end * 0.5f).magnitude, 0.5f);
        }

        private static Vector3 PointAt(float along, Vector3 end, Vector3 aside) =>
            DiveBindingRopeShape.PointAt(Vector3.zero, end, along, aside, 1f, 0.3f, 1.6f, 0.5f);
    }
}
