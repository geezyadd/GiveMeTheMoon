using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveRockPathLayoutTests {
        private static readonly Vector3 From = new(0f, -300f, -1500f);
        private static readonly Vector3 To = new(0f, -40f, -200f);

        private static readonly DiveRockPathShape Shape = new() {
            Gap = new Vector2(50f, 70f), SideSway = 45f, SideSwayLength = 520f, HeightSway = 20f,
            HeightSwayLength = 370f, StraightEnd = 120f
        };

        [Test]
        public void TheNextRockIsNeverFarAndThePathReachesItsEnd() {
            Vector3 previous = From;
            foreach (Vector3 point in Build(Shape)) {
                Assert.That(Vector3.Distance(previous, point), Is.InRange(50f, 95f));
                previous = point;
            }

            Assert.Less(Vector3.Distance(previous, To), 95f);
        }

        [Test]
        public void ThePathStaysWithinItsSway() {
            Vector3 forward = (To - From).normalized;
            foreach (Vector3 point in Build(Shape))
                Assert.Less(Vector3.ProjectOnPlane(point - From, forward).magnitude, 50f);
        }

        [Test]
        public void AShapeThatIsNotSetStillEnds() =>
            Assert.Less(Build(new DiveRockPathShape { SideSwayLength = 1f, HeightSwayLength = 1f, StraightEnd = 1f }).Count, 1400);

        private static List<Vector3> Build(DiveRockPathShape shape) =>
            DiveRockPathLayout.Build(From, To, shape, new System.Random(1));
    }
}
