using Features.PlayerReplicaModule.Receiving;
using NUnit.Framework;

namespace Features.PlayerReplicaModule.Editor.Tests {
    public sealed class OwnerStampTests {
        private const double MAX_SKEW = 0.25d;

        [Test]
        public void WhenTheOwnerStampIsCloseToTheServerEstimate_ThenTheOwnerStampIsTaken() =>
            Assert.AreEqual(99.98d, OwnerStamp.Choose(99.98d, 99.97d, 100d, MAX_SKEW), 1e-9);

        [Test]
        public void WhenTheOwnerClockIsNotSyncedYet_ThenTheServerEstimateIsTaken() =>
            Assert.AreEqual(99.97d, OwnerStamp.Choose(12.5d, 99.97d, 100d, MAX_SKEW), 1e-9);

        [Test]
        public void WhenTheOwnerStampIsAfterTheServerNow_ThenItIsHeldAtNow() =>
            Assert.AreEqual(100d, OwnerStamp.Choose(100.05d, 99.97d, 100d, MAX_SKEW), 1e-9);

        [Test]
        public void WhenTheOwnerStampIsBroken_ThenTheServerEstimateIsTaken() {
            Assert.AreEqual(99.97d, OwnerStamp.Choose(double.NaN, 99.97d, 100d, MAX_SKEW), 1e-9);
            Assert.AreEqual(99.97d, OwnerStamp.Choose(double.PositiveInfinity, 99.97d, 100d, MAX_SKEW), 1e-9);
        }
    }
}
