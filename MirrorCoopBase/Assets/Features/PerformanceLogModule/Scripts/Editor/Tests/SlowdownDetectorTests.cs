using NUnit.Framework;

namespace Features.PerformanceLogModule.Editor.Tests {
    public sealed class SlowdownDetectorTests {
        [Test]
        public void WhenFramesAreSlowForAWhile_ThenItStartsAndEndsWithThem() {
            SlowdownDetector detector = new();
            Assert.AreEqual(SlowdownChange.None, Feed(detector, 0.02f, 300));
            Assert.AreEqual(SlowdownChange.Started, Feed(detector, 0.06f, 60));
            Assert.AreEqual(0.02f, detector.UsualSeconds, 0.001f);
            Assert.AreEqual(SlowdownChange.Ended, Feed(detector, 0.02f, 60));
            Assert.AreEqual(3.4f, detector.Seconds, 0.3f);
        }

        [Test]
        public void WhenOneFrameIsLong_OrTheSlowOnesAreStillFast_ThenItIsNoSlowdown() {
            SlowdownDetector detector = new();
            Feed(detector, 0.02f, 300);
            Assert.AreEqual(SlowdownChange.None, Feed(detector, 0.4f, 1));
            Assert.AreEqual(SlowdownChange.None, Feed(detector, 0.02f, 60));

            detector.Clear();
            Feed(detector, 0.005f, 1000);
            Assert.AreEqual(SlowdownChange.None, Feed(detector, 0.012f, 100));
        }

        [Test]
        public void WhenItStays_ThenItIsTheUsualPaceFromThenOn() {
            SlowdownDetector detector = new();
            Feed(detector, 0.02f, 300);
            Assert.AreEqual(SlowdownChange.Ended, Feed(detector, 0.05f, 300));
            Assert.AreEqual(0.05f, detector.UsualSeconds, 0.001f);
            Assert.AreEqual(SlowdownChange.None, Feed(detector, 0.05f, 100));
        }

        // The last change of the stretch.
        private static SlowdownChange Feed(SlowdownDetector detector, float seconds, int frames) {
            SlowdownChange last = SlowdownChange.None;
            for (int i = 0; i < frames; i++) {
                SlowdownChange change = detector.Add(seconds);
                if (change != SlowdownChange.None)
                    last = change;
            }

            return last;
        }
    }
}
