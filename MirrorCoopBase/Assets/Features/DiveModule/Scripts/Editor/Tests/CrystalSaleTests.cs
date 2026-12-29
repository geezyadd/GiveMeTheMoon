using Features.DiveModule.Sale;
using NUnit.Framework;

namespace Features.DiveModule.Editor.Tests {
    // A sale goes in a bounded number of crystals; the shop's pulse swells, springs back and settles.
    public sealed class CrystalSaleTests {
        [TestCase(1, 1)]
        [TestCase(5, 5)]
        [TestCase(14, 14)]
        [TestCase(50, 13)]
        [TestCase(5000, 14)]
        public void WhenAPocketIsSplit_ThenItGoesInAtMostTheMostFlights(int carried, int flights) {
            var split = new CrystalSaleSplit(carried * 15L, carried, 14);
            int sold = 0;
            for (int left = carried; left > 0; left -= split.CrystalsPerFlight)
                sold++;

            Assert.AreEqual(flights, sold);
        }

        [Test]
        public void WhenCrystalsLand_ThenEachIsStrongerAndTheLastTheStrongest() {
            var split = new CrystalSaleSplit(10, 10, 14);
            Assert.Less(split.Strength(9, 2f), split.Strength(5, 2f));
            Assert.AreEqual(2f, split.Strength(0, 2f));
        }

        [Test]
        public void WhenTheShopIsKicked_ThenItSwellsSpringsBackAndSettles() {
            var spring = new CrystalPulseSpring();
            spring.Kick(0.07f, 5f);
            float highest = 0f;
            float lowest = 0f;
            for (int i = 0; i < 180; i++) {
                spring.Advance(1f / 60f, 5f, 0.3f, 0.14f);
                highest = UnityEngine.Mathf.Max(highest, spring.Value);
                lowest = UnityEngine.Mathf.Min(lowest, spring.Value);
            }

            Assert.Greater(highest, 0.03f);
            Assert.Less(lowest, -0.005f);
            Assert.AreEqual(0f, spring.Value);
        }

        [Test]
        public void WhenManyCrystalsLandAtOnce_ThenTheShopStaysUnderTheMost() {
            var spring = new CrystalPulseSpring();
            for (int i = 0; i < 20; i++)
                spring.Kick(0.07f, 5f);
            spring.Advance(0.05f, 5f, 0.3f, 0.14f);

            Assert.LessOrEqual(spring.Value, 0.14f);
        }
    }
}
