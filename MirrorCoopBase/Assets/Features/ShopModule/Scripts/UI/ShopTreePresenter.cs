using System.Collections.Generic;
using Features.HandWeaponModule.Scripts;
using Features.MvpModule;
using Features.ShopModule.Scripts.Configurations;
using Features.ShopModule.Scripts.Core;
using Features.ShopModule.Scripts.Data;
using Features.ShopModule.Scripts.Generated;
using Features.UpgradeModule;

namespace Features.ShopModule.Scripts.UI {
    // The tree of the open shop tab: a node per hand weapon or upgrade level. The server checks every purchase again.
    public sealed class ShopTreePresenter : PresenterBehaviour<ShopTreeViewBase> {
        private const string PRICE_FORMAT = "{0:N0}";
        private const string FREE = "Free";
        private const string UPGRADE_STATS_FORMAT = "{0}  >  {1}";
        private const string GOAL_FORMAT = "Opens at shop level {0}.\n{1}";
        private const string HAND_WEAPON_STATS_FORMAT = "Range {0:0} m";

        private readonly ShopTreeModel _shopTreeModel;
        private readonly IShopTreeService _shopTreeService;
        private readonly IReadOnlyWalletModel _walletModel;
        private readonly OwnUpgradesModel _ownUpgrades;
        private readonly ShopPurchaseRequestEventClass _shopPurchaseRequestEventClass;
        private readonly IShopStock _stock;
        private readonly ShopNewStockModel _newStock;
        private readonly OwnCarriedTools _carriedTools;
        private readonly ShopCatalog _shopCatalog;

        public ShopTreePresenter(
            ShopTreeModel shopTreeModel,
            IShopTreeService shopTreeService,
            IReadOnlyWalletModel walletModel,
            OwnUpgradesModel ownUpgrades,
            ShopPurchaseRequestEventClass shopPurchaseRequestEventClass,
            IShopStock stock,
            ShopNewStockModel newStock,
            OwnCarriedTools carriedTools,
            ShopCatalog shopCatalog) {
            _shopCatalog = shopCatalog;
            _carriedTools = carriedTools;
            _shopTreeModel = shopTreeModel;
            _shopTreeService = shopTreeService;
            _walletModel = walletModel;
            _ownUpgrades = ownUpgrades;
            _shopPurchaseRequestEventClass = shopPurchaseRequestEventClass;
            _stock = stock;
            _newStock = newStock;
        }

        protected override void OnViewSet() {
            View.OnNodeClicked += OnNodeClicked;
            View.OnNodePointed += OnNodePointed;
            _stock.OnChanged += Refresh;
            _shopTreeModel.OnTreeChanged += OnTreeChanged;
            _walletModel.OnBalanceChanged += Refresh;
            _ownUpgrades.OnChanged += Refresh;
            _carriedTools.OnChanged += Refresh;
            OnTreeChanged();
        }

        protected override void OnDisposed() {
            View.OnNodeClicked -= OnNodeClicked;
            View.OnNodePointed -= OnNodePointed;
            _stock.OnChanged -= Refresh;
            _shopTreeModel.OnTreeChanged -= OnTreeChanged;
            _walletModel.OnBalanceChanged -= Refresh;
            _ownUpgrades.OnChanged -= Refresh;
            _carriedTools.OnChanged -= Refresh;
        }

        private void OnTreeChanged() {
            if (_shopTreeModel.Tree == null)
                return;

            IReadOnlyList<ShopTreeNode> nodes = _shopTreeModel.Tree.Nodes;
            List<ShopTreeNodePlace> places = new(nodes.Count);
            foreach (ShopTreeNode node in nodes)
                places.Add(new ShopTreeNodePlace(node.Cell, node.OpensAfter));

            View.SetPlaces(places);
            Refresh();
        }

        private void Refresh() {
            ShopTreeDefinition tree = _shopTreeModel.Tree;
            if (tree == null)
                return;

            List<ShopTreeNodeDisplay> displays = new(tree.Nodes.Count);
            for (int i = 0; i < tree.Nodes.Count; i++) {
                ShopTreeNodeState state = _shopTreeService.StateOf(tree, i, _ownUpgrades.Levels);
                bool isNew = IsNew(tree, i, state);
                displays.Add(tree.Nodes[i].IsHandWeapon
                    ? HandWeaponDisplay(tree.Nodes[i], state, isNew)
                    : UpgradeDisplay(tree.Nodes[i], state, isNew));
            }

            View.SetNodes(displays);
        }

        private bool IsNew(ShopTreeDefinition tree, int index, ShopTreeNodeState state) =>
            state != ShopTreeNodeState.Hidden && IsInStock(tree.Nodes[index]) && (tree.Nodes[index].Tier > _stock.StartTier || tree.Nodes[index].Blueprint > 0)
            && _newStock.IsSeen(tree.name, index) == false;

        // A bought hand weapon can be bought again once the player no longer carries it: in place of a lost one. An ability
        // is bought once.
        private ShopTreeNodeDisplay HandWeaponDisplay(ShopTreeNode node, ShopTreeNodeState state, bool isNew) {
            HandWeaponDefinition weapon = node.HandWeapon;
            bool isAffordable = _walletModel.Balance >= weapon.Price;
            bool isSold = ShopToolRule.CanBuy(weapon.Price, _carriedTools.Has(weapon))
                && ShopToolRule.IsBoughtAbility(_shopCatalog.HandWeapons, _ownUpgrades.Levels.HandWeaponsBought, weapon) == false
                && ShopToolRule.IsReplaced(_shopCatalog.HandWeapons, _ownUpgrades.Levels.HandWeaponsBought, weapon) == false;
            return new ShopTreeNodeDisplay(weapon.DisplayName, node.Icon, node.Accent, 0,
                isSold ? FormatPrice(weapon.Price) : string.Empty,
                string.Format(HAND_WEAPON_STATS_FORMAT, weapon.Weapon.RangeMeters), weapon.Description, state,
                isAffordable, isSold && isAffordable && state is ShopTreeNodeState.Open or ShopTreeNodeState.Bought, isNew);
        }

        private ShopTreeNodeDisplay UpgradeDisplay(ShopTreeNode node, ShopTreeNodeState state, bool isNew) {
            UpgradeDefinition upgrade = node.Upgrade;
            long price = upgrade.Levels[node.Level].Price;
            bool isAffordable = _walletModel.Balance >= price;
            return new ShopTreeNodeDisplay(upgrade.DisplayName, node.Icon, node.Accent, node.Level,
                state == ShopTreeNodeState.Bought ? string.Empty : FormatPrice(price),
                string.Format(UPGRADE_STATS_FORMAT, upgrade.FormatValue(node.Level - 1), upgrade.FormatValue(node.Level)),
                IsInStock(node) ? upgrade.Description : string.Format(GOAL_FORMAT, node.Tier, upgrade.Description), state, isAffordable, isAffordable && state == ShopTreeNodeState.Open, isNew);
        }

        private bool IsInStock(ShopTreeNode node) =>
            node.IsInStock(_stock.OpenTier, _stock.Blueprints);

        private static string FormatPrice(long price) =>
            price > 0 ? string.Format(PRICE_FORMAT, price) : FREE;

        private void OnNodePointed(int index) {
            ShopTreeDefinition tree = _shopTreeModel.Tree;
            // A goal that is not in stock yet stays unseen: it is news once its level opens it.
            if (tree == null || _newStock.IsSeen(tree.name, index) || IsInStock(tree.Nodes[index]) == false)
                return;

            _newStock.MarkSeen(tree.name, index);
            Refresh();
        }

        private void OnNodeClicked(int index) {
            int entry = _shopTreeService.EntryOf(_shopTreeModel.Tree.Nodes[index]);
            if (entry >= 0)
                _shopPurchaseRequestEventClass.InvokePurchaseRequested(entry);
        }
    }
}
