using System.Linq;
using Features.PlaneModule.Yellow;
using Features.UpgradeModule;
using NUnit.Framework;
using UnityEditor;

namespace Features.PlaneModule.Editor.Tests {
    public sealed class YellowPlaneCallTests {
        private const string CONFIGURATION = "Assets/Features/PlaneModule/GameResources/Configurations/PlaneConfiguration_Default.asset";
        private const int CARTRIDGES = 3;

        private readonly YellowPlaneCallSettings _settings = new();

        [TestCase(0, 0.49f, false)]
        [TestCase(0, 0.5f, true)]
        [TestCase(1, 0.69f, false)]
        [TestCase(1, 0.7f, true)]
        [TestCase(2, 0.89f, false)]
        [TestCase(2, 0.9f, true)]
        [TestCase(3, 1f, false)]
        public void ACartridgeComesAtItsShare(int offered, float share, bool isDue) =>
            Assert.AreEqual(isDue, YellowPlaneCallRule.IsNextDue(offered, CARTRIDGES, false, share, _settings));

        [Test]
        public void TheNoteComesWellBeforeTheFirstCartridge() {
            Assert.IsFalse(YellowPlaneCallRule.IsIntroDue(0, _settings.IntroShare - 0.01f, _settings));
            Assert.IsTrue(YellowPlaneCallRule.IsIntroDue(0, _settings.IntroShare, _settings));
            Assert.IsFalse(YellowPlaneCallRule.IsFirstDue(CARTRIDGES, _settings.IntroShare, 1000f, _settings));
        }

        [Test]
        public void TheFirstFlightForTheCrewIsNeverRightAfterTheNote() {
            Assert.IsFalse(YellowPlaneCallRule.IsFirstDue(CARTRIDGES, 1f, _settings.AfterIntroSeconds - 1f, _settings));
            Assert.IsTrue(YellowPlaneCallRule.IsFirstDue(CARTRIDGES, _settings.Shares[0], _settings.AfterIntroSeconds, _settings));
        }

        [Test]
        public void WhenOneIsStillOnTheIsland_ThenTheNextOneWaits() =>
            Assert.IsFalse(YellowPlaneCallRule.IsNextDue(1, CARTRIDGES, true, 1f, _settings));

        [Test]
        public void WhenNobodyFetchedIt_ThenThePlaneComesAgainAfterItsPause() {
            Assert.IsFalse(YellowPlaneCallRule.IsAgainDue(true, _settings.AgainSeconds - 1f, _settings));
            Assert.IsTrue(YellowPlaneCallRule.IsAgainDue(true, _settings.AgainSeconds, _settings));
            Assert.IsFalse(YellowPlaneCallRule.IsAgainDue(false, _settings.AgainSeconds * 2f, _settings));
        }

        [Test]
        public void TheConfigurationHasAShareForEveryCartridgeAndLeavesThePlaneOut() {
            YellowPlaneCallSettings settings = AssetDatabase.LoadAssetAtPath<PlaneConfiguration>(CONFIGURATION).YellowCalls;

            Assert.AreEqual(CARTRIDGES, settings.Shares.Count);
            CollectionAssert.IsOrdered(settings.Shares);
            Assert.AreEqual(0.8f, settings.Shares[CARTRIDGES - 1], 0.001f);
            Assert.LessOrEqual(settings.IntroShare, settings.Shares[0]);
            Assert.AreEqual(8, settings.NotCounted.Count);
            Assert.IsTrue(settings.NotCounted.All(upgrade => upgrade != null && upgrade.Id.StartsWith("plane")));
        }
    }
}
