using Features.DiveModule.Sync;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveRockMotionTests {
        [Test]
        public void WhenTimePasses_ThenTheRockFliesStraightAndTurnsEvenly() {
            var motion = new DiveRockMotion(100d, new Vector3(1f, 2f, 3f), Quaternion.Euler(10f, 20f, 30f),
                new Vector3(2f, 0f, 0f), new Vector3(0f, 90f * Mathf.Deg2Rad, 0f));

            Pose pose = motion.At(101.5d);

            Assert.That(Vector3.Distance(pose.position, new Vector3(4f, 2f, 3f)), Is.LessThan(0.001f));
            Quaternion expected = Quaternion.AngleAxis(135f, Vector3.up) * Quaternion.Euler(10f, 20f, 30f);
            Assert.That(Quaternion.Angle(pose.rotation, expected), Is.LessThan(0.1f));
        }

        [Test]
        public void WhenTheMomentIsBeforeTheMotion_ThenItIsAtItsStart() {
            var motion = new DiveRockMotion(100d, Vector3.one, Quaternion.identity, Vector3.right, Vector3.up);

            Assert.That(motion.At(99d).position, Is.EqualTo(Vector3.one));
        }

        [Test]
        public void WhenTheRockDoesNotTurn_ThenItsRotationStays() {
            Quaternion rotation = Quaternion.Euler(40f, 50f, 60f);
            var motion = new DiveRockMotion(0d, Vector3.zero, rotation, Vector3.zero, Vector3.zero);

            Assert.That(Quaternion.Angle(motion.At(1000d).rotation, rotation), Is.LessThan(0.1f));
        }

        [Test]
        public void WhenABiggerRockIsTurned_ThenItsSurfaceIsFurtherOff() {
            var still = new Pose(Vector3.zero, Quaternion.identity);
            var turned = new Pose(Vector3.zero, Quaternion.AngleAxis(10f, Vector3.up));

            Assert.That(DiveRockMotion.SurfaceError(still, turned, 10f),
                Is.EqualTo(10f * DiveRockMotion.SurfaceError(still, turned, 1f)).Within(0.001f));
        }
    }
}
