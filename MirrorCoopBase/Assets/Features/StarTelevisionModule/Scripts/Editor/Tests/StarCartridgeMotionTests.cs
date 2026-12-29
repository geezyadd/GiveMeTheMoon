using Features.StarTelevisionModule.Television;
using NUnit.Framework;
using UnityEngine;

namespace Features.StarTelevisionModule.Editor.Tests {
    public sealed class StarCartridgeMotionTests {
        private const float STEP = 1f / 60f;

        private readonly StarCartridgeMotion _motion = new();
        private readonly Pose _landing = new(new Vector3(0f, -1.1f, 1.2f), Quaternion.Euler(-90f, 0f, 0f));

        [Test]
        public void ItNeverJumpsAndEndsWhereItLies() {
            Pose from = _motion.Hang(3f);
            Vector3 last = from.position;
            for (float time = 0f; time <= _motion.DurationSeconds; time += STEP) {
                Vector3 now = _motion.Sample(from, _landing, time).position;
                Assert.Less(Vector3.Distance(last, now), 0.12f, $"at {time:F2} s");
                last = now;
            }

            Pose end = _motion.Sample(from, _landing, _motion.DurationSeconds);
            Assert.Less(Vector3.Distance(_landing.position, end.position), 0.001f);
            Assert.Less(Quaternion.Angle(_landing.rotation, end.rotation), 0.1f);
        }

        [Test]
        public void ItComesThroughTheGlassEdgeFirst() {
            Pose touching = _motion.Sample(_motion.Hang(0f), _landing, _motion.TouchSeconds);
            Assert.Less(Vector3.Angle(Vector3.up, touching.rotation * Vector3.forward), 1f, "the cover is not up");
            Assert.Less(Vector3.Angle(Vector3.forward, touching.rotation * Vector3.down), 1f, "the lower edge is not first");
        }

        [Test]
        public void ItNeverSinksUnderTheFloor() {
            Pose from = _motion.Hang(0f);
            for (float time = 0f; time <= _motion.DurationSeconds; time += STEP)
                Assert.GreaterOrEqual(_motion.Sample(from, _landing, time).position.y, _landing.position.y - 0.001f);
        }
    }
}
