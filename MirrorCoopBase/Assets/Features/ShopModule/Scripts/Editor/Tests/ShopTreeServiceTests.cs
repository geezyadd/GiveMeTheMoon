using System.Collections.Generic;
using System.Linq;
using Features.ShopModule.Scripts.Configurations;
using Features.ShopModule.Scripts.Core;
using Features.UpgradeModule;
using NUnit.Framework;
using UnityEditor;

namespace Features.ShopModule.Editor.Tests {
    // The shipped shop trees: what is open at a run's start, what a purchase opens, and that all of it can be reached.
    public sealed class ShopTreeServiceTests {
        private const string CATALOG_PATH = "Assets/Features/ShopModule/GameResources/Configurations/ShopCatalog_Default.asset";

        private ShopCatalog _catalog;
        private ShopTreeDefinition _tools;
        private ShopTreeDefinition _upgrades;
        private LevelsStub _levels;
        private ShopTreeService _service;

        [SetUp]
        public void SetUp() {
            _catalog = AssetDatabase.LoadAssetAtPath<ShopCatalog>(CATALOG_PATH);
            _tools = _catalog.Tabs[0].Tree;
            _upgrades = _catalog.Tabs[1].Tree;
            _levels = new LevelsStub();
            _service = new ShopTreeService(_catalog, new AllStock());
        }

        [Test]
        public void WhenNothingIsBought_ThenOnlyTheFreeDrillIsOpenAmongTheTools() {
            List<int> open = OpenNodes(_tools);

            Assert.AreEqual(1, open.Count);
            Assert.AreEqual(0, _tools.Nodes[open[0]].HandWeapon.Price);
        }

        [Test]
        public void WhenTheDrillIsNotTaken_ThenItIsTheOnlyToolShown() {
            int drill = OpenNodes(_tools)[0];
            for (int i = 0; i < _tools.Nodes.Count; i++)
                Assert.AreEqual(i != drill, _service.StateOf(_tools, i, _levels) == ShopTreeNodeState.Hidden);

            Buy(_tools.Nodes[drill]);
            for (int i = 0; i < _tools.Nodes.Count; i++)
                Assert.AreNotEqual(ShopTreeNodeState.Hidden, _service.StateOf(_tools, i, _levels));
        }

        [Test]
        public void WhenALevelIsOpen_ThenTheNextDrillPowerIsShownAsTheGoal([Values(1, 2, 3, 4, 5)] int level) {
            ShopTreeService service = new(_catalog, new Stock(level));
            Buy(_tools.Nodes[OpenNodes(_tools)[0]]);

            bool isBeforeInStock = true;
            for (int step = 1; step <= 4; step++) {
                int index = _tools.Nodes.ToList().FindIndex(node => node.IsHandWeapon == false && node.Upgrade.Id == "drill-damage" && node.Level == step);
                bool isInStock = _tools.Nodes[index].Tier <= level;
                ShopTreeNodeState state = service.StateOf(_tools, index, _levels);
                Assert.AreEqual(isInStock || isBeforeInStock, state != ShopTreeNodeState.Hidden, $"drill power {step}");
                if (isInStock == false)
                    Assert.AreNotEqual(ShopTreeNodeState.Open, state, $"drill power {step}");
                isBeforeInStock = isInStock;
            }
        }

        [Test]
        public void WhenNothingIsBought_ThenOnlyTheUpgradesThatWaitForNothingAreOpen() {
            for (int i = 0; i < _upgrades.Nodes.Count; i++) {
                ShopTreeNodeState expected = _upgrades.Nodes[i].OpensAfter.Count == 0 ? ShopTreeNodeState.Open : ShopTreeNodeState.Locked;
                Assert.AreEqual(expected, _service.StateOf(_upgrades, i, _levels));
            }
        }

        [Test]
        public void WhenNothingIsBought_ThenNoOtherEntryOfTheToolsCanBeBought() {
            foreach (ShopTreeNode node in _tools.Nodes)
                Assert.AreEqual(node.IsHandWeapon && node.HandWeapon.Price == 0, _service.IsOpen(_service.EntryOf(node), _levels));
        }

        [Test]
        public void WhenEveryOpenNodeIsBoughtInTurn_ThenTheWholeTreeIsBought([Values(0, 1, 2, 3, 4)] int tab) {
            ShopTreeDefinition tree = _catalog.Tabs[tab].Tree;
            for (int i = 0; i < tree.Nodes.Count; i++) {
                List<int> open = OpenNodes(tree);
                Assert.Greater(open.Count, 0, $"Nothing is open after {i} purchases.");
                Buy(tree.Nodes[open[0]]);
            }

            for (int i = 0; i < tree.Nodes.Count; i++)
                Assert.AreEqual(ShopTreeNodeState.Bought, _service.StateOf(tree, i, _levels));
        }

        [Test]
        public void WhenAToolIsBought_ThenItCanBeBoughtAgain() {
            ShopTreeNode drill = _tools.Nodes[OpenNodes(_tools)[0]];
            Buy(drill);

            Assert.IsTrue(_service.IsOpen(_service.EntryOf(drill), _levels));
        }

        [Test]
        public void WhenAToolIsBought_ThenTheOthersAreNot() {
            int bought = ShopHandWeaponsBought.With(0, 2);

            Assert.IsTrue(ShopHandWeaponsBought.Contains(bought, 2));
            Assert.IsFalse(ShopHandWeaponsBought.Contains(bought, 0));
            Assert.IsFalse(ShopHandWeaponsBought.Contains(bought, 1));
        }

        [Test]
        public void WhenTheTreeIsShown_ThenEveryNodeHasAnIconAndACellOfItsOwn([Values(0, 1, 2, 3, 4)] int tab) {
            HashSet<UnityEngine.Vector2> cells = new();
            foreach (ShopTreeNode node in _catalog.Tabs[tab].Tree.Nodes) {
                Assert.IsNotNull(node.Icon);
                Assert.IsTrue(cells.Add(node.Cell), $"Two nodes stand at {node.Cell}.");
            }
        }

        [Test]
        public void WhenEveryTreeIsBought_ThenNoUpgradeHasALevelLeft() {
            foreach (UpgradeDefinition upgrade in _catalog.Upgrades.Upgrades) {
                int nodes = 0;
                foreach (ShopTabDefinition tab in _catalog.Tabs)
                    foreach (ShopTreeNode node in tab.Tree.Nodes)
                        nodes += node.SellsUpgrade(upgrade) ? 1 : 0;
                Assert.AreEqual(upgrade.Levels.Count - 1, nodes, upgrade.DisplayName);
            }
        }

        [Test]
        public void WhenTheTabsAreShown_ThenTheUpgradesTabSellsOnlyThePlayersOwn() {
            foreach (ShopTreeNode node in _upgrades.Nodes)
                Assert.IsFalse(node.Upgrade.IsCrewWide, node.Upgrade.DisplayName);
        }

        [Test]
        public void WhenTheRopedHoleIsBought_ThenTheTwoItWasMadeOfAreNotSoldAgain() {
            int roped = -1;
            for (int i = 0; i < _catalog.HandWeapons.Count; i++)
                if (_catalog.HandWeapons[i].Replaces.Count > 0)
                    roped = i;

            Assert.AreEqual(2, _catalog.HandWeapons[roped].Replaces.Count);
            int bought = ShopHandWeaponsBought.With(0, roped);
            foreach (Features.HandWeaponModule.Scripts.HandWeaponDefinition replaced in _catalog.HandWeapons[roped].Replaces) {
                Assert.IsFalse(ShopToolRule.IsReplaced(_catalog.HandWeapons, 0, replaced));
                Assert.IsTrue(ShopToolRule.IsReplaced(_catalog.HandWeapons, bought, replaced));
            }

            Assert.IsFalse(ShopToolRule.IsReplaced(_catalog.HandWeapons, bought, _catalog.HandWeapons[roped]));
        }

        private List<int> OpenNodes(ShopTreeDefinition tree) {
            List<int> open = new();
            for (int i = 0; i < tree.Nodes.Count; i++)
                if (_service.StateOf(tree, i, _levels) == ShopTreeNodeState.Open)
                    open.Add(i);

            return open;
        }

        private void Buy(ShopTreeNode node) {
            int entry = _service.EntryOf(node);
            Assert.IsTrue(_service.IsOpen(entry, _levels));
            if (_catalog.TryGetHandWeapon(entry, out int index))
                _levels.HandWeaponsBought = ShopHandWeaponsBought.With(_levels.HandWeaponsBought, index);
            else
                _levels.Raise(node.Upgrade);
        }

        private sealed class LevelsStub : IUpgradeLevels {
            private readonly Dictionary<string, int> _levels = new();

            public bool IsRunOn => true;
            public int HandWeaponsBought { get; set; }

            public void Raise(UpgradeDefinition upgrade) =>
                _levels[upgrade.Id] = LevelOf(upgrade) + 1;

            public int LevelOf(UpgradeDefinition upgrade) =>
                _levels.TryGetValue(upgrade.Id, out int level) ? level : 0;

            public float ValueOf(UpgradeDefinition upgrade) =>
                upgrade.Levels[LevelOf(upgrade)].Value;

            public bool TryGetNext(UpgradeDefinition upgrade, out UpgradeLevel next) {
                int level = LevelOf(upgrade) + 1;
                next = level < upgrade.Levels.Count ? upgrade.Levels[level] : default;
                return level < upgrade.Levels.Count;
            }
        }

        private sealed class Stock : IShopStock {
            public int OpenTier { get; }
            public int Blueprints => 0;
            public int StartTier => 1;

            public Stock(int openTier) =>
                OpenTier = openTier;

            public event System.Action OnChanged {
                add { }
                remove { }
            }
        }

        // Every tier open: the trees as the lobby shows them.
        private sealed class AllStock : IShopStock {
            public int OpenTier => int.MaxValue;
            public int Blueprints => int.MaxValue;
            public int StartTier => 1;

            public event System.Action OnChanged {
                add { }
                remove { }
            }
        }
    }
}
