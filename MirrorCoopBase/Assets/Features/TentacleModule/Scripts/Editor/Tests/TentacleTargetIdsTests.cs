using Features.TentacleModule.Scripts.Core;
using NUnit.Framework;

namespace Features.TentacleModule.Editor.Tests {
    public sealed class TentacleTargetIdsTests {
        [TestCase(1)]
        [TestCase(123456)]
        [TestCase(int.MaxValue)]
        public void AnId_SurvivesTheRoundTrip(int id) {
            Assert.That(TentacleTargetIds.TryUnpack(TentacleTargetIds.Pack(id), out int unpacked), Is.True);
            Assert.That(unpacked, Is.EqualTo(id));
        }

        [Test]
        public void OtherTargets_AreNotTentacles() {
            Assert.That(TentacleTargetIds.TryUnpack(0x3EUL << 56 | 5UL, out _), Is.False);
            Assert.That(TentacleTargetIds.TryUnpack(0UL, out _), Is.False);
        }
    }
}
