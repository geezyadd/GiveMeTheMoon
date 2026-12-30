using NUnit.Framework;

namespace Features.PerformanceLogModule.Editor.Tests {
    public sealed class PerformanceRulesTests {
        [TestCase(8f, 3f, 20f, 0f, FrameLimiter.VideoCard)]
        [TestCase(20f, 3f, 8f, 0f, FrameLimiter.MainThread)]
        [TestCase(8f, 20f, 9f, 0f, FrameLimiter.RenderThread)]
        [TestCase(8f, 3f, 5f, 16.7f, FrameLimiter.FpsLimit)]
        [TestCase(8f, 3f, 20f, 16.7f, FrameLimiter.VideoCard)]
        [TestCase(0f, 0f, 0f, 16.7f, FrameLimiter.Unknown)]
        public void TheLongestOfAFrame_HoldsItBack(float main, float render, float card, float limit, FrameLimiter expected) =>
            Assert.AreEqual(expected, FrameLimiterRule.Of(main, render, card, limit));

        [TestCase(0.02f, 5f, SlowdownCause.VideoCard)]
        [TestCase(0.04f, 5f, SlowdownCause.SlowerProcessor)]
        [TestCase(0.02f, 60f, SlowdownCause.OtherPrograms)]
        public void ASlowdown_IsTheComputersFault_OnlyWithASignOfIt(float sum, float others, SlowdownCause expected) {
            var before = new FrameNumbers { [FrameNumber.FixedSum] = 0.02f, [FrameNumber.OthersLoad] = 5f };
            var during = new FrameNumbers {
                [FrameNumber.FixedSum] = sum, [FrameNumber.OthersLoad] = others,
                [FrameNumber.MainThread] = 10f, [FrameNumber.VideoCard] = 30f
            };

            Assert.AreEqual(expected, SlowdownCauseRule.Of(before, during));
        }

        [Test]
        public void TheTally_NamesTheLongestFirst() {
            FrameLimiterTally tally = new();
            tally.Add(FrameLimiter.MainThread, 1f);
            tally.Add(FrameLimiter.VideoCard, 3f);

            Assert.AreEqual("VideoCard:75%,MainThread:25%", tally.Format());
        }

        [Test]
        public void TheStats_ShowTheStutterAnAverageHides() {
            FrameStats stats = new();
            for (int i = 0; i < 99; i++)
                stats.Add(0.01f);
            stats.Add(0.1f);
            stats.Finish();

            Assert.AreEqual(100f / 1.09f, stats.AverageFps, 0.1f);
            Assert.AreEqual(10f, stats.OnePercentLowFps, 0.01f);
            Assert.AreEqual(100f, stats.WorstMilliseconds, 0.01f);
        }

        [Test]
        public void TheComputersLoad_MeasuresItsSum() {
            ComputerLoad load = new();
            load.Measure();

            Assert.Greater(load.SumMilliseconds, 0f);
        }
    }
}
