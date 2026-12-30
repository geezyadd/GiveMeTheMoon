using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveAsteroidBreakupLayoutTests {
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        public void WithNoOverlapShardsStartClearOfEachOther(int count) {
            const float size = 2f;
            float distance = DiveAsteroidBreakupLayout.ShardDistance(size, count, 0f);
            for (int i = 0; i < count; i++)
            for (int j = i + 1; j < count; j++) {
                Vector3 first = DiveAsteroidBreakupLayout.ShardDirection(i, count) * distance;
                Vector3 second = DiveAsteroidBreakupLayout.ShardDirection(j, count) * distance;
                Assert.GreaterOrEqual(Vector3.Distance(first, second), size);
            }
        }

        [Test]
        public void WithOverlapShardsStartInsideEachOther() {
            const float size = 2f;
            float distance = DiveAsteroidBreakupLayout.ShardDistance(size, 2, 0.3f);
            Assert.Greater(distance, 0f);
            Assert.Less(2f * distance, size);
        }

        [Test]
        public void SingleShardStaysInTheMiddle() =>
            Assert.AreEqual(0f, DiveAsteroidBreakupLayout.ShardDistance(2f, 1, 0.3f));

        [Test]
        public void CrystalsLeaveAcrossTheLineOfTwoShards() {
            Vector3 line = DiveAsteroidBreakupLayout.ShardDirection(0, 2);
            for (int i = 0; i < 6; i++)
                Assert.AreEqual(0f, Vector3.Dot(line, DiveAsteroidBreakupLayout.CrystalDirection(i, 6)), 0.001f);
        }

        [Test]
        public void PieceIsNeverWiderThanItsShareOfTheRock() {
            Assert.AreEqual(2.8f, DiveAsteroidBreakupLayout.ShardSize(3f, 4f, 0.7f), 0.001f);
            Assert.AreEqual(2.5f, DiveAsteroidBreakupLayout.ShardSize(2.5f, 4f, 0.7f), 0.001f);
        }
    }
}
