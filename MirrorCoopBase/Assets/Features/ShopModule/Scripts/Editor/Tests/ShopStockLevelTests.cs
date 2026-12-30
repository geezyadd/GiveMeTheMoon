using System.Collections.Generic;
using System.Linq;
using Features.DiveModule.Progress;
using Features.DiveModule.Sectors;
using Features.ShopModule.Scripts.Configurations;
using Features.ShopModule.Scripts.Core;
using NUnit.Framework;
using UnityEditor;

namespace Features.ShopModule.Editor.Tests {
    // The shop's trees against the levels the crew's experience opens.
    public sealed class ShopStockLevelTests {
        // A plane waits for its blueprint and for the crew's level.
        private const int JUNK_PLANE_TIER = 3;
        private const int EMERALD_PLANE_TIER = 4;
        private const int SPACE_SHIP_TIER = 5;

        private DiveProgressConfiguration _progress;
        private int[] _tierExperience;
        private List<ShopTreeDefinition> _trees;

        private int LastTier => _progress.StartTier + _tierExperience.Length;

        [SetUp]
        public void SetUp() {
            _progress = LoadAll<DiveProgressConfiguration>().Single();
            _tierExperience = LoadAll<DiveSectorsConfiguration>().Single().TierExperience(1);
            _trees = LoadAll<ShopTreeDefinition>().ToList();
        }

        [Test]
        public void EveryLevelNeedsMoreExperienceThanTheOneBefore() {
            for (int i = 1; i < _tierExperience.Length; i++)
                Assert.Greater(_tierExperience[i], _tierExperience[i - 1]);
        }

        [Test]
        public void EveryLevelOpensSomethingAndNothingIsOutOfReach() {
            HashSet<int> tiers = _trees.SelectMany(tree => tree.Nodes).Select(node => node.Tier).ToHashSet();

            for (int tier = _progress.StartTier + 1; tier <= LastTier; tier++)
                Assert.IsTrue(tiers.Contains(tier), $"level {tier} opens nothing");
            Assert.LessOrEqual(tiers.Max(), LastTier);
        }

        [Test]
        public void ALevelBringsAtMostFourNewToys() {
            foreach (IGrouping<int, ShopTreeNode> level in _trees.SelectMany(tree => tree.Nodes)
                         .Where(node => node.Tier > _progress.StartTier && (node.IsHandWeapon || node.Level == 1))
                         .Where(IsAToy).GroupBy(node => node.Tier))
                Assert.LessOrEqual(level.Count(), 4, $"level {level.Key}");
        }

        [Test]
        public void ANodeNeverOpensBeforeTheOnesItWaitsFor() {
            foreach (ShopTreeDefinition tree in _trees)
                foreach (ShopTreeNode node in tree.Nodes)
                    foreach (int before in node.OpensAfter)
                        Assert.GreaterOrEqual(node.Tier, tree.Nodes[before].Tier, tree.name);
        }

        [Test]
        public void EveryLevelHasNamesToTell() {
            ShopStockNews news = new(LoadAll<ShopCatalog>().Single());

            for (int tier = _progress.StartTier + 1; tier <= LastTier; tier++)
                Assert.IsNotEmpty(DiveStockNewsText.Of(news.NamesOpened(new DiveStock(tier - 1, 0), new DiveStock(tier, 0)), _progress.NoticeMostNames), $"level {tier}");
        }

        [Test]
        public void ThePlaneWaitsForTheFirstBlueprint() {
            ShopTreeDefinition plane = _trees.Single(tree => tree.name == "ShopTree_Plane");
            ShopStockNews news = new(LoadAll<ShopCatalog>().Single());

            Assert.IsFalse(plane.HasStock(LastTier, 0));
            Assert.IsFalse(plane.HasStock(_progress.StartTier, 3));
            Assert.IsTrue(plane.HasStock(JUNK_PLANE_TIER, 1));
            CollectionAssert.Contains(NamesOfBlueprint(news, JUNK_PLANE_TIER, 1), "Junk plane");
            CollectionAssert.Contains(NamesOfBlueprint(news, EMERALD_PLANE_TIER, 2), "Emerald plane");
            CollectionAssert.AreEqual(new[] { "Space ship" }, NamesOfBlueprint(news, SPACE_SHIP_TIER, 3));
        }

        [Test]
        public void ThePlanesUpgradesAreNewsOnlyWithTheirPlane() {
            ShopStockNews news = new(LoadAll<ShopCatalog>().Single());

            for (int tier = _progress.StartTier + 1; tier <= LastTier; tier++)
                Assert.IsFalse(news.NamesOpened(new DiveStock(tier - 1, 0), new DiveStock(tier, 0)).Any(name => name.StartsWith("Plane")),
                    $"level {tier}");
            CollectionAssert.Contains(NamesOfBlueprint(news, LastTier, 1), "Plane boost");
        }

        [Test]
        public void ManyNamesAreCutShort() {
            Assert.AreEqual("Rope", DiveStockNewsText.Of(new[] { "Rope" }, 3));
            Assert.AreEqual("A, B and 2 more", DiveStockNewsText.Of(new[] { "A", "B", "C", "D" }, 2));
        }

        private static IReadOnlyList<string> NamesOfBlueprint(ShopStockNews news, int tier, int blueprint) =>
            news.NamesOpened(new DiveStock(tier, blueprint - 1), new DiveStock(tier, blueprint));

        // Something new to play with; the rest are better numbers of what the crew has.
        private static bool IsAToy(ShopTreeNode node) =>
            node.IsHandWeapon || node.Upgrade.Id is "drill-beam" or "drill-ricochet" or "drill-ricochet-split" or "backpack"
                or "drill-drones" or "collector-drones";

        private static IEnumerable<T> LoadAll<T>() where T : UnityEngine.Object =>
            AssetDatabase.FindAssets("t:" + typeof(T).Name)
                .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)));
    }
}
