using System.Collections.Generic;
using Features.HandWeaponModule.Scripts;
using Features.MvpModule;
using Features.ShopModule.Scripts.Configurations;
using Features.ShopModule.Scripts.Core;
using Features.ShopModule.Scripts.Data;
using Features.ShopModule.Scripts.Generated;
using Features.UpgradeModule;
using Features.UpgradeModule.Generated;

namespace Features.ShopModule.Scripts.UI {
    // The tree of the open shop tab: a node per hand weapon or upgrade level. The server checks every purchase again.
    public sealed class ShopTreePresenter : PresenterBehaviour<ShopTreeViewBase> {
        private const string PRICE_FORMAT = "{0:N0}";
        private const string FREE = "Free";
        private const string UPGRADE_STATS_FORMAT = "{0}  >  {1}";
        private const string HAND_WEAPON_STATS_FORMAT = "Range {0:0} m";

        private readonly ShopTreeModel _shopTreeModel;
        private readonly IShopTreeService _shopTreeService;
        private readonly IReadOnlyWalletModel _walletModel;
        private readonly IReadOnlyCrewUpgradesModel _crewUpgradesModel;
        private readonly ShopPurchaseRequestEventClass _shopPurchaseRequestEventClass;

        public ShopTreePresenter(
            ShopTreeModel shopTreeModel,
            IShopTreeService shopTreeService,
            IReadOnlyWalletModel walletModel,
            IReadOnlyCrewUpgradesModel crewUpgradesModel,
            ShopPurchaseRequestEventClass shopPurchaseRequestEventClass) {
            _shopTreeModel = shopTreeModel;
            _shopTreeService = shopTreeService;
            _walletModel = walletModel;
            _crewUpgradesModel = crewUpgradesModel;
            _shopPurchaseRequestEventClass = shopPurchaseRequestEventClass;
        }

        protected override void OnViewSet() {
            View.OnNodeClicked += OnNodeClicked;
            _shopTreeModel.OnTreeChanged += OnTreeChanged;
            _walletModel.OnBalanceChanged += Refresh;
            _walletModel.OnHandWeaponsBoughtChanged += Refresh;
            _crewUpgradesModel.OnLevelsChanged += Refresh;
            OnTreeChanged();
        }

        protected override void OnDisposed() {
            View.OnNodeClicked -= OnNodeClicked;
            _shopTreeModel.OnTreeChanged -= OnTreeChanged;
            _walletModel.OnBalanceChanged -= Refresh;
            _walletModel.OnHandWeaponsBoughtChanged -= Refresh;
            _crewUpgradesModel.OnLevelsChanged -= Refresh;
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
                ShopTreeNodeState state = _shopTreeService.StateOf(tree, i, _walletModel.HandWeaponsBought);
                displays.Add(tree.Nodes[i].IsHandWeapon
                    ? HandWeaponDisplay(tree.Nodes[i], state)
                    : UpgradeDisplay(tree.Nodes[i], state));
            }

            View.SetNodes(displays);
        }

        // A bought hand weapon can be bought again: for a crewmate, or in place of a lost one.
        private ShopTreeNodeDisplay HandWeaponDisplay(ShopTreeNode node, ShopTreeNodeState state) {
            HandWeaponDefinition weapon = node.HandWeapon;
            bool isAffordable = _walletModel.Balance >= weapon.Price;
            return new ShopTreeNodeDisplay(weapon.DisplayName, node.Icon, node.Accent, 0, FormatPrice(weapon.Price),
                string.Format(HAND_WEAPON_STATS_FORMAT, weapon.Weapon.RangeMeters), weapon.Description, state,
                isAffordable, isAffordable && state != ShopTreeNodeState.Locked);
        }

        private ShopTreeNodeDisplay UpgradeDisplay(ShopTreeNode node, ShopTreeNodeState state) {
            UpgradeDefinition upgrade = node.Upgrade;
            long price = upgrade.Levels[node.Level].Price;
            bool isAffordable = _walletModel.Balance >= price;
            return new ShopTreeNodeDisplay(upgrade.DisplayName, node.Icon, node.Accent, node.Level,
                state == ShopTreeNodeState.Bought ? string.Empty : FormatPrice(price),
                string.Format(UPGRADE_STATS_FORMAT, upgrade.FormatValue(node.Level - 1), upgrade.FormatValue(node.Level)),
                upgrade.Description, state, isAffordable, isAffordable && state == ShopTreeNodeState.Open);
        }

        private static string FormatPrice(long price) =>
            price > 0 ? string.Format(PRICE_FORMAT, price) : FREE;

        private void OnNodeClicked(int index) {
            int entry = _shopTreeService.EntryOf(_shopTreeModel.Tree.Nodes[index]);
            if (entry >= 0)
                _shopPurchaseRequestEventClass.InvokePurchaseRequested(entry);
        }
    }
}
