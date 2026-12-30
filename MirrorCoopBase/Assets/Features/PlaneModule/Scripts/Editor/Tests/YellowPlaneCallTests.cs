using Features.DiveModule.Sectors;
using Features.PlaneModule.Yellow;
using NUnit.Framework;
using UnityEditor;

namespace Features.PlaneModule.Editor.Tests {
    public sealed class YellowPlaneCallTests {
        private const string SECTORS = "Assets/Features/DiveModule/GameResources/Configurations/DiveSectorsConfiguration_Default.asset";
        private const int CARTRIDGES = 3;

        private static readonly int[] Needed = { 100, 300, 900 };

        [TestCase(0, 99, false)]
        [TestCase(0, 100, true)]
        [TestCase(1, 299, false)]
        [TestCase(1, 300, true)]
        [TestCase(2, 899, false)]
        [TestCase(2, 900, true)]
        [TestCase(3, 100000, false)]
        public void ACartridgeComesAtItsExperience(int offered, int experience, bool isDue) =>
            Assert.AreEqual(isDue, YellowPlaneCallRule.IsNextDue(offered, false, experience, Needed, 1f));

        [TestCase(299, false)]
        [TestCase(300, true)]
        public void ABiggerCrewNeedsMoreForACartridge(int experience, bool isDue) =>
            Assert.AreEqual(isDue, YellowPlaneCallRule.IsNextDue(0, false, experience, Needed, 3f));

        [Test]
        public void WhenOneIsStillOnTheIsland_ThenTheNextOneWaits() =>
            Assert.IsFalse(YellowPlaneCallRule.IsNextDue(1, true, 100000, Needed, 1f));

        [Test]
        public void EveryCartridgeHasItsExperience() {
            DiveSectorsConfiguration sectors = AssetDatabase.LoadAssetAtPath<DiveSectorsConfiguration>(SECTORS);

            Assert.AreEqual(CARTRIDGES, sectors.CartridgeExperience.Count);
            Assert.Greater(sectors.CartridgeExperience[0], 0);
            for (int i = 1; i < CARTRIDGES; i++)
                Assert.Greater(sectors.CartridgeExperience[i], sectors.CartridgeExperience[i - 1]);
        }
    }
}
