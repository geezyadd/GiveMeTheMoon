using NUnit.Framework;

namespace Features.BackpackFlightModule.Editor.Tests {
    public sealed class JetpackFuelTests {
        [Test]
        public void AFullJetpackGivesAsManyBurstsAsItHolds() {
            float fuel = 3f;
            int bursts = 0;
            while (JetpackFuel.HasJump(fuel)) {
                fuel = JetpackFuel.Spend(fuel);
                bursts++;
            }

            Assert.AreEqual(3, bursts);
        }

        [Test]
        public void NearTheShopOneBurstComesBackInItsTime() {
            float fuel = 0f;
            for (int i = 0; i < 50; i++)
                fuel = JetpackFuel.Step(fuel, 3, true, 1f, 0.02f);

            Assert.IsTrue(JetpackFuel.HasJump(fuel));
            Assert.AreEqual(1f, fuel, 0.001f);
        }

        [TestCase(0.99f, 0)]
        [TestCase(1.9999f, 2)]
        [TestCase(3f, 3)]
        public void OnlyWholeBurstsCount(float fuel, int jumps) =>
            Assert.AreEqual(jumps, JetpackFuel.JumpsLeft(fuel));

        [Test]
        public void TheRefillNeverOverfills() =>
            Assert.AreEqual(3f, JetpackFuel.Step(2.99f, 3, true, 1f, 1f));

        [Test]
        public void AwayFromTheShopNothingComesBack() =>
            Assert.AreEqual(1f, JetpackFuel.Step(1f, 3, false, 1f, 1f));
    }
}
