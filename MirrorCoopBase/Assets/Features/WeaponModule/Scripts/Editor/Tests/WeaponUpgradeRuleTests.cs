using System.Collections.Generic;
using Features.UpgradeModule;
using Features.WeaponModule.Scripts.Definitions;
using NUnit.Framework;
using UnityEditor;

namespace Features.WeaponModule.Editor.Tests {
    // The shipped drill: plain until its upgrades are bought, and each gives it its own thing.
    public sealed class WeaponUpgradeRuleTests {
        private const string DRILL_PATH = "Assets/Features/WeaponModule/GameResources/Weapons/Drill.asset";
        private const string CRUSHER_PATH = "Assets/Features/WeaponModule/GameResources/Weapons/CrusherDrill.asset";

        private WeaponDefinition _drill;
        private LevelsStub _holder;

        [SetUp]
        public void SetUp() {
            _drill = AssetDatabase.LoadAssetAtPath<WeaponDefinition>(DRILL_PATH);
            _holder = new LevelsStub();
        }

        [Test]
        public void WhenNothingIsBought_ThenTheDrillOnlyDrillsUpClose() {
            Assert.AreEqual(_drill.DamagePerHit, WeaponUpgradeRule.Damage(_drill, _holder));
            Assert.AreEqual(_drill.RangeMeters, WeaponUpgradeRule.RangeMeters(_drill, _holder));
            Assert.AreEqual(0f, WeaponUpgradeRule.LandingBreakSpeed(_drill, _holder));
            Assert.AreEqual(0f, WeaponUpgradeRule.DurabilitySharePerHit(_drill, _holder));
        }

        [Test]
        public void WhenTheBeamIsBought_ThenTheDrillReachesFartherAndOnlyTheFarStrikeIsTheBeam() {
            _holder.Raise(_drill.BeamUpgrade);

            Assert.AreEqual(_drill.BeamUpgrade.Levels[1].Value, WeaponUpgradeRule.RangeMeters(_drill, _holder));
            Assert.Greater(WeaponUpgradeRule.RangeMeters(_drill, _holder), _drill.RangeMeters);
            Assert.IsFalse(WeaponUpgradeRule.IsBeamAlone(_drill, _drill.RangeMeters));
            Assert.IsTrue(WeaponUpgradeRule.IsBeamAlone(_drill, 10f));
        }

        [Test]
        public void WhenTheOthersAreBought_ThenEachSwitchesItsOwnNumberOn() {
            _holder.Raise(_drill.LandingBreakUpgrade);
            Assert.AreEqual(_drill.LandingBreakSpeed, WeaponUpgradeRule.LandingBreakSpeed(_drill, _holder));
            Assert.AreEqual(0f, WeaponUpgradeRule.DurabilitySharePerHit(_drill, _holder));

            _holder.Raise(_drill.CrushUpgrade);
            Assert.AreEqual(_drill.DurabilitySharePerHit, WeaponUpgradeRule.DurabilitySharePerHit(_drill, _holder));
        }

        [Test]
        public void WhenTheRicochetIsBought_ThenEachLevelGivesItsHops() {
            Assert.AreEqual(0, WeaponUpgradeRule.Ricochets(_drill, _holder));
            for (int level = 1; level < _drill.RicochetUpgrade.Levels.Count; level++) {
                _holder.Raise(_drill.RicochetUpgrade);
                Assert.AreEqual((int)_drill.RicochetUpgrade.Levels[level].Value, WeaponUpgradeRule.Ricochets(_drill, _holder));
            }

            Assert.AreEqual(0, WeaponUpgradeRule.Ricochets(_drill, null));
        }

        [Test]
        public void WhenTheSplitIsBought_ThenTheBeamHopsOnToSeveralRocksAtOnce() {
            Assert.AreEqual(1, WeaponUpgradeRule.RicochetBeams(_drill, _holder));
            _holder.Raise(_drill.RicochetSplitUpgrade);
            Assert.AreEqual(4, WeaponUpgradeRule.RicochetBeams(_drill, _holder));
            Assert.AreEqual(1, WeaponUpgradeRule.RicochetBeams(_drill, null));
        }

        [Test]
        public void WhenAWeaponWaitsForNoUpgrade_ThenItsNumbersCountForAnyHolder() {
            WeaponDefinition crusher = AssetDatabase.LoadAssetAtPath<WeaponDefinition>(CRUSHER_PATH);

            Assert.AreEqual(crusher.DurabilitySharePerHit, WeaponUpgradeRule.DurabilitySharePerHit(crusher, null));
            Assert.AreEqual(crusher.RangeMeters, WeaponUpgradeRule.RangeMeters(crusher, null));
        }

        private sealed class LevelsStub : IUpgradeLevels {
            private readonly Dictionary<string, int> _levels = new();

            public bool IsRunOn => true;
            public int HandWeaponsBought => 0;

            public void Raise(UpgradeDefinition upgrade) =>
                _levels[upgrade.Id] = LevelOf(upgrade) + 1;

            public int LevelOf(UpgradeDefinition upgrade) =>
                _levels.TryGetValue(upgrade.Id, out int level) ? level : 0;

            public float ValueOf(UpgradeDefinition upgrade) =>
                upgrade.Levels[LevelOf(upgrade)].Value;

            public bool TryGetNext(UpgradeDefinition upgrade, out UpgradeLevel next) {
                next = default;
                return false;
            }
        }
    }
}
