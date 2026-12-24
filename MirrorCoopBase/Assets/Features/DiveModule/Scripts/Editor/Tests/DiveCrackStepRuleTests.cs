using Features.DiveModule.Cracking;
using NUnit.Framework;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveCrackStepRuleTests {
        private const int STEPS = 8;
        private const float UNEVENNESS = 0.6f;
        private const float RUSH = 0.75f;

        [Test]
        public void WholeRockHasNoCracksAndABrokenOneAll() {
            Assert.AreEqual(0f, Shown(0f, 5));
            Assert.AreEqual(1f, Shown(1f, 5));
        }

        [Test]
        public void FirstHitOpensACrackAtOnce() =>
            Assert.Greater(Shown(0.001f, 5), 0.03f);

        [Test]
        public void CracksNeverCloseAndOpenInAsManyJumpsAsAsked([Values(1, 5, 5147, 41163)] int seed) {
            int jumps = 0;
            float previous = 0f;
            for (int i = 1; i < 2000; i++) {
                float shown = Shown(i / 2000f, seed);
                Assert.GreaterOrEqual(shown, previous);
                if (shown > previous)
                    jumps++;
                previous = shown;
            }
            Assert.AreEqual(STEPS, jumps);
        }

        [Test]
        public void JumpsComeFasterTowardTheBreak() {
            float firstHalf = JumpsBetween(0f, 0.5f);
            float secondHalf = JumpsBetween(0.5f, 1f);
            Assert.Greater(secondHalf, firstHalf);
        }

        private static int JumpsBetween(float from, float to) {
            int jumps = 0;
            for (int i = 1; i <= 1000; i++)
                if (DiveCrackStepRule.Shown(from + (to - from) * i / 1001f, 20, 0f, RUSH, 1)
                    > DiveCrackStepRule.Shown(from + (to - from) * (i - 1) / 1001f, 20, 0f, RUSH, 1))
                    jumps++;
            return jumps;
        }

        private static float Shown(float progress, int seed) =>
            DiveCrackStepRule.Shown(progress, STEPS, UNEVENNESS, RUSH, seed);
    }
}
