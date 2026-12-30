using NUnit.Framework;

namespace Features.DiveModule.Editor.Tests {
    // The HUD counter follows the crystals that arrive and always ends at the synced pocket.
    public sealed class DiveCrystalCountModelTests {
        [Test]
        public void WhenTheServerPaysBeforeTheCrystalsArrive_ThenTheCounterGrowsWithEachOne() {
            var model = new DiveCrystalCountModel();
            model.Expect();
            model.Expect();
            model.SetOwned(2, 20);
            Assert.AreEqual(0, model.Count);

            model.Arrive();
            Assert.AreEqual(1, model.Count);
            model.Arrive();
            Assert.AreEqual(2, model.Count);
        }

        [Test]
        public void WhenCrystalsAreSoldInFlight_ThenTheCounterStaysAtThePocket() {
            var model = new DiveCrystalCountModel();
            model.SetOwned(8, 20);
            model.Expect();
            model.SetOwned(0, 20);
            Assert.AreEqual(0, model.Count);

            model.Arrive();
            Assert.AreEqual(0, model.Count);
        }

        [Test]
        public void WhenTheSceneGoesWithCrystalsInFlight_ThenTheCounterShowsThePocket() {
            var model = new DiveCrystalCountModel();
            model.Expect();
            model.SetOwned(6, 20);
            model.ForgetFlying();
            Assert.AreEqual(6, model.Count);
        }
    }
}
