using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveRockFlightTests {
        private static readonly Vector3 Start = new(0f, 0f, -200f);
        private static readonly Pose Rest = new(new Vector3(0f, -300f, -1500f), Quaternion.Euler(10f, 20f, 30f));

        [Test]
        public void ItGoesFromTheBlastToItsPlace() {
            Assert.AreEqual(0f, Vector3.Distance(Start, At(0f).position), 0.01f);
            Assert.AreEqual(0f, Vector3.Distance(Rest.position, At(1f).position), 0.01f);
            Assert.Less(Quaternion.Angle(Rest.rotation, At(1f).rotation), 0.1f);
        }

        [Test]
        public void ItSlowsDownOnTheWay() {
            float first = Vector3.Distance(At(0f).position, At(0.1f).position);
            float last = Vector3.Distance(At(0.9f).position, At(1f).position);
            Assert.Greater(first, last * 20f);
        }

        private static Pose At(float progress) =>
            DiveRockFlight.At(Start, Rest, Vector3.up, 720f, progress);
    }
}
