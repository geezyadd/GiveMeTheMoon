using System.Collections.Generic;
using System.Linq;
using Features.DiveModule;
using Features.DiveModule.Progress;
using Features.DiveModule.Sectors;
using Features.ShopModule.Scripts.Configurations;
using Features.UpgradeModule;
using NUnit.Framework;
using UnityEditor;

namespace Features.ShopModule.Editor.Tests {
    // The sectors' rocks against the shop's prices, for a crew of one.
    public sealed class SectorBudgetTests {
        [Test]
        public void TheFieldHoldsTheExperienceForEveryStep() {
            foreach (SectorBudget.StepBudget step in Count().SelectMany(budget => budget.Steps))
                Assert.IsTrue(step.IsReachable, $"tier {step.Tier}");
        }

        [Test]
        public void TheFieldHoldsTheExperienceForEveryCartridge() =>
            Assert.Less(LoadAll<DiveSectorsConfiguration>().Single().CartridgeExperience.Max(), Count().Sum(budget => budget.Experience));

        [Test]
        public void EveryUpgradeIsPaidForOnce() {
            long all = LoadAll<ShopTreeDefinition>().SelectMany(tree => tree.Nodes)
                .Sum(node => node.IsHandWeapon ? node.HandWeapon.Price : node.Upgrade.Levels[node.Level].Price);

            Assert.AreEqual(all, Count().Sum(budget => budget.GoodsPrice));
        }

        [Test]
        public void AHigherLevelIsNeverWorse() {
            foreach (UpgradeDefinition upgrade in LoadAll<ShopTreeDefinition>().SelectMany(tree => tree.Nodes)
                         .Where(node => node.IsHandWeapon == false && node.Upgrade.Id is not ("plane_rocket_reload" or "binding-cooldown")).Select(node => node.Upgrade).Distinct())
                for (int level = 1; level < upgrade.Levels.Count; level++)
                    Assert.Greater(upgrade.Levels[level].Value, upgrade.Levels[level - 1].Value, $"{upgrade.DisplayName} {level}");
        }

        private static List<SectorBudget> Count() =>
            new SectorBudgetCounter(LoadAll<DiveAsteroidFieldConfiguration>().Single(), LoadAll<DiveSectorsConfiguration>().Single(),
                LoadAll<DiveProgressConfiguration>().Single(), LoadAll<ShopTreeDefinition>()).Count(1);

        private static IEnumerable<T> LoadAll<T>() where T : UnityEngine.Object =>
            AssetDatabase.FindAssets("t:" + typeof(T).Name)
                .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)));
    }
}
