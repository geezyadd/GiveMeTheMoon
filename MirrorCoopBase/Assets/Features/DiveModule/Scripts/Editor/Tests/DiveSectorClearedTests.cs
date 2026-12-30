using Features.DiveModule.Sectors;
using NUnit.Framework;
using UnityEditor;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveSectorClearedTests {
        [TestCase(100f, 100f, 0f)]
        [TestCase(30f, 100f, 0.7f)]
        [TestCase(0f, 100f, 1f)]
        [TestCase(120f, 100f, 0f)]
        [TestCase(0f, 0f, 0f)]
        public void TheClearedShareIsWhatNoLongerPays(float left, float whole, float expected) =>
            Assert.AreEqual(expected, DiveSectorClearedRule.ShareCleared(left, whole), 0.001f);

        [Test]
        public void EverySectorHoldsItsOwnBeltAndOpensItsStepsAfterTheOnesBefore() {
            DiveSectorsConfiguration sectors = Load();
            int steps = 0;
            for (int i = 0; i < sectors.Sectors.Count; i++) {
                DiveSector sector = sectors.Sectors[i];
                Assert.AreEqual(i, sectors.SectorAt((sector.Distance.x + sector.Distance.y) * 0.5f), sector.Name);
                Assert.AreEqual(steps, sectors.StepsBefore(i), sector.Name);
                steps += sector.Stock.Count;
            }

            Assert.AreEqual(0, sectors.SectorAt(0f));
            Assert.AreEqual(sectors.Sectors.Count - 1, sectors.SectorAt(10000f));
        }

        private static DiveSectorsConfiguration Load() =>
            AssetDatabase.LoadAssetAtPath<DiveSectorsConfiguration>(
                "Assets/Features/DiveModule/GameResources/Configurations/DiveSectorsConfiguration_Default.asset");
    }
}
