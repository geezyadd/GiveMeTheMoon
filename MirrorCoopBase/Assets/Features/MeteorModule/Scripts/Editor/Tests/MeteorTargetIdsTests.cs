using Features.MeteorModule.Scripts.Core;
using NUnit.Framework;

namespace Features.MeteorModule.Editor.Tests {
    public sealed class MeteorTargetIdsTests {
        [TestCase(1, 0)]
        [TestCase(42, 7)]
        [TestCase(int.MaxValue, 65535)]
        public void Pack_RoundTrips(int showerId, int index) {
            Assert.That(MeteorTargetIds.TryUnpack(MeteorTargetIds.Pack(showerId, index), out int unpackedShower, out int unpackedIndex), Is.True);
            Assert.That(unpackedShower, Is.EqualTo(showerId));
            Assert.That(unpackedIndex, Is.EqualTo(index));
        }

        [Test]
        public void TryUnpack_RejectsOtherTargets() {
            Assert.That(MeteorTargetIds.TryUnpack(0xF100000000000005UL, out _, out _), Is.False);
            Assert.That(MeteorTargetIds.TryUnpack(0xDEB0000000000001UL, out _, out _), Is.False);
        }
    }
}
