using Features.WeaponModule.Scripts.Feel;
using NUnit.Framework;

namespace Features.WeaponModule.Editor.Tests {
    // The orb in the hand after a throw: gone, growing back small, full only when the next throw is ready.
    public sealed class ThrownOrbChargeTests {
        private const float COOLDOWN = 10f;
        private const float POP = 0.2f;

        [Test]
        public void WhenJustThrown_ThenTheOrbIsGone() =>
            Assert.AreEqual(0f, ThrownOrbCharge.SizeAt(0f, COOLDOWN, POP));

        [Test]
        public void WhenTheCooldownStillRuns_ThenTheOrbIsSmallerThanAReadyOne() {
            Assert.Greater(ThrownOrbCharge.SizeAt(5f, COOLDOWN, POP), 0f);
            Assert.LessOrEqual(ThrownOrbCharge.SizeAt(9.99f, COOLDOWN, POP), ThrownOrbCharge.CHARGING_SIZE);
        }

        [Test]
        public void WhenReady_ThenTheOrbPopsToItsFullSize() =>
            Assert.AreEqual(1f, ThrownOrbCharge.SizeAt(COOLDOWN + POP, COOLDOWN, POP), 1e-4f);

        [Test]
        public void WhenNeverThrown_ThenTheOrbIsFull() =>
            Assert.AreEqual(1f, ThrownOrbCharge.SizeAt(float.PositiveInfinity, COOLDOWN, POP));
    }
}
