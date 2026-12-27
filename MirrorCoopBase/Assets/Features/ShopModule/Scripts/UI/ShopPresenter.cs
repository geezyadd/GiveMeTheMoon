using System.Collections.Generic;
using Features.BackpackModule;
using Features.BackpackModule.Generated;
using Features.HandWeaponModule.Scripts;
using Features.MvpModule;
using Features.PlayerLifeModule.Scripts;
using Features.ShipDamageModule.Scripts.Repair;
using Features.ShipModule.Scripts;
using Features.ShopModule.Scripts.Configurations;
using Features.ShopModule.Scripts.Core;
using Features.ShopModule.Scripts.Data;
using Features.ShopModule.Scripts.Generated;
using Features.UpgradeModule;

namespace Features.ShopModule.Scripts.UI {
    public sealed class ShopPresenter : PresenterBehaviour<ShopViewBase> {
        private const string MODULE_TYPE_FORMAT = "Module: {0}";
        private const string TOOL_TYPE_FORMAT = "Tool: repairs {0}";
        private const string HAND_WEAPON_TYPE = "Hand weapon";
        private const string HAND_WEAPON_STATS_FORMAT = "Damage {0:0.##}   One shot every {1:0.#} s   Range {2:0} m";
        private const string BACKPACK_TYPE = "Backpack";
        private const string BACKPACK_STATS_FORMAT = "Rope pull x{0:0.#}";
        private const string PRICE_FORMAT = "{0:N0}";
        private const string SALE_BOUGHT_HERE = "Bought at this station: full price back";
        private const string SALE_ELSEWHERE = "Bought elsewhere: half price";
        private const string SALE_OCCUPIED = "Someone is sitting at it: selling stands them up.";

        private readonly ShopCatalog _shopCatalog;
        private readonly IReadOnlyWalletModel _walletModel;
        private readonly IShopItemStatsService _shopItemStatsService;
        private readonly IShopPurchaseService _shopPurchaseService;
        private readonly ShopPurchaseRequestEventClass _shopPurchaseRequestEventClass;
        private readonly ShopModel _shopModel;
        private readonly ShopTreeModel _shopTreeModel;
        private readonly ShopSaleOfferModel _shopSaleOfferModel;
        private readonly ShopSaleRequestEventClass _shopSaleRequestEventClass;
        private readonly IPlayerBodyRegistry _playerBodyRegistry;
        private readonly OwnUpgradesModel _ownUpgrades;
        private readonly ShopUpgradeDisplays _upgradeDisplays;
        private readonly IShopStock _stock;

        // The local player's backpack: only its next level can be bought.
        private IReadOnlyPlayerBackpackModel _localBackpack;

        public ShopPresenter(
            ShopCatalog shopCatalog,
            IReadOnlyWalletModel walletModel,
            IShopItemStatsService shopItemStatsService,
            IShopPurchaseService shopPurchaseService,
            ShopPurchaseRequestEventClass shopPurchaseRequestEventClass,
            ShopModel shopModel,
            ShopTreeModel shopTreeModel,
            ShopSaleOfferModel shopSaleOfferModel,
            ShopSaleRequestEventClass shopSaleRequestEventClass,
            IPlayerBodyRegistry playerBodyRegistry,
            OwnUpgradesModel ownUpgrades,
            IShopStock stock) {
            _stock = stock;
            _ownUpgrades = ownUpgrades;
            _upgradeDisplays = new ShopUpgradeDisplays(ownUpgrades);
            _playerBodyRegistry = playerBodyRegistry;
            _shopSaleOfferModel = shopSaleOfferModel;
            _shopSaleRequestEventClass = shopSaleRequestEventClass;
            _shopCatalog = shopCatalog;
            _walletModel = walletModel;
            _shopItemStatsService = shopItemStatsService;
            _shopPurchaseService = shopPurchaseService;
            _shopPurchaseRequestEventClass = shopPurchaseRequestEventClass;
            _shopModel = shopModel;
            _shopTreeModel = shopTreeModel;
        }

        protected override void OnViewSet() {
            View.SetTabs(CreateTabTitles());
            View.SetItems(CreateDisplays());
            View.OnBuyClicked += OnBuyClicked;
            View.OnTabClicked += OnTabClicked;
            View.OnCloseClicked += OnCloseClicked;
            View.OnSellClicked += OnSellClicked;
            _walletModel.OnBalanceChanged += OnBalanceChanged;
            _ownUpgrades.OnChanged += OnUpgradesChanged;
            _stock.OnChanged += ShowStockedTabs;
            _shopSaleOfferModel.OnChanged += OnSaleOfferChanged;
            _playerBodyRegistry.OnClientBodiesChanged += BindLocalBackpack;
            BindLocalBackpack();
            OnBalanceChanged();
            OnSaleOfferChanged();
            ShowStockedTabs();
            OnTabClicked(0);
        }

        protected override void OnDisposed() {
            View.OnBuyClicked -= OnBuyClicked;
            View.OnTabClicked -= OnTabClicked;
            View.OnCloseClicked -= OnCloseClicked;
            View.OnSellClicked -= OnSellClicked;
            _walletModel.OnBalanceChanged -= OnBalanceChanged;
            _ownUpgrades.OnChanged -= OnUpgradesChanged;
            _stock.OnChanged -= ShowStockedTabs;
            _shopSaleOfferModel.OnChanged -= OnSaleOfferChanged;
            _playerBodyRegistry.OnClientBodiesChanged -= BindLocalBackpack;
            UnbindLocalBackpack();
        }

        private IReadOnlyList<ShopItemDisplay> CreateDisplays() {
            List<ShopItemDisplay> displays = new(_shopCatalog.EntryCount);
            foreach (ModuleDefinition module in _shopCatalog.Modules)
                displays.Add(new ShopItemDisplay(
                    module.DisplayName,
                    string.Format(MODULE_TYPE_FORMAT, module.SlotType),
                    _shopItemStatsService.FormatStats(module),
                    module.Description,
                    string.Format(PRICE_FORMAT, module.Price),
                    module.Icon,
                    _shopCatalog.TabOfModule(module.SlotType),
                    module.Price));

            foreach (RepairToolDefinition tool in _shopCatalog.Tools)
                displays.Add(new ShopItemDisplay(
                    tool.DisplayName,
                    string.Format(TOOL_TYPE_FORMAT, tool.Repairs),
                    string.Empty,
                    tool.Description,
                    string.Format(PRICE_FORMAT, tool.Price),
                    tool.Icon,
                    _shopCatalog.TabOfRepairTools(),
                    tool.Price));

            foreach (HandWeaponDefinition handWeapon in _shopCatalog.HandWeapons)
                displays.Add(new ShopItemDisplay(
                    handWeapon.DisplayName,
                    HAND_WEAPON_TYPE,
                    string.Format(HAND_WEAPON_STATS_FORMAT, handWeapon.Weapon.DamagePerHit, 1f / handWeapon.Weapon.ShotsPerSecond, handWeapon.Weapon.RangeMeters),
                    handWeapon.Description,
                    string.Format(PRICE_FORMAT, handWeapon.Price),
                    handWeapon.Icon,
                    _shopCatalog.TabOfHandWeapon(handWeapon),
                    handWeapon.Price));

            AddBackpackDisplays(displays);
            for (int i = displays.Count; i < _shopCatalog.EntryCount; i++)
                displays.Add(UpgradeDisplay(i));

            return displays;
        }

        private IReadOnlyList<string> CreateTabTitles() {
            List<string> titles = new(_shopCatalog.Tabs.Count);
            foreach (ShopTabDefinition tab in _shopCatalog.Tabs)
                titles.Add(tab.Title);
            return titles;
        }

        // A tree whose every node still waits for a higher level or a blueprint has nothing to show: its tab comes with the first of them.
        private void ShowStockedTabs() {
            for (int i = 0; i < _shopCatalog.Tabs.Count; i++) {
                ShopTreeDefinition tree = _shopCatalog.Tabs[i].Tree;
                View.SetTabShown(i, tree == null || tree.HasStock(_stock.OpenTier, _stock.Blueprints));
            }
        }

        private void OnTabClicked(int index) {
            if (index < 0 || index >= _shopCatalog.Tabs.Count)
                return;

            _shopTreeModel.Show(_shopCatalog.Tabs[index].Tree);
            View.ShowTab(index, SectionOf(_shopCatalog.Tabs[index]));
        }

        // Every level after the one every player starts with, in order.
        private void AddBackpackDisplays(List<ShopItemDisplay> displays) {
            BackpackCatalog backpacks = _shopCatalog.Backpacks;
            if (backpacks == null)
                return;

            for (int tier = 1; tier < backpacks.Tiers.Count; tier++) {
                BackpackTier backpack = backpacks.Tiers[tier];
                displays.Add(new ShopItemDisplay(
                    backpack.DisplayName,
                    BACKPACK_TYPE,
                    string.Format(BACKPACK_STATS_FORMAT, backpack.PullMultiplier),
                    backpack.Description,
                    string.Format(PRICE_FORMAT, backpack.Price),
                    backpack.Icon,
                    _shopCatalog.TabOfBackpacks(),
                    backpack.Price));
            }
        }

        private ShopItemDisplay UpgradeDisplay(int entryIndex) {
            _shopCatalog.TryGetUpgrade(entryIndex, out UpgradeDefinition upgrade, out _);
            return _upgradeDisplays.Create(upgrade, _shopCatalog.TabOfUpgrade(upgrade));
        }

        private void OnUpgradesChanged() {
            for (int i = _shopCatalog.UpgradeEntryStart; i < _shopCatalog.EntryCount; i++)
                View.SetItem(i, UpgradeDisplay(i));

            OnBalanceChanged();
        }

        private void OnBalanceChanged() {
            int localTier = _localBackpack != null ? _localBackpack.Tier : 0;
            int tierCount = _shopCatalog.Backpacks != null ? _shopCatalog.Backpacks.Tiers.Count : 0;
            for (int i = 0; i < _shopCatalog.EntryCount; i++) {
                bool isAffordable = _shopPurchaseService.CanAfford(_walletModel.Balance, i, _ownUpgrades.Levels);
                if (_shopCatalog.TryGetBackpackTier(i, out int tier))
                    isAffordable &= BackpackUpgradeRule.CanUpgrade(localTier, tier, tierCount);

                View.SetItemAffordable(i, isAffordable);
            }
        }

        private void BindLocalBackpack() {
            PlayerLifeBody body = _playerBodyRegistry.LocalBody;
            PlayerBackpack backpack = body != null ? body.GetComponent<PlayerBackpack>() : null;
            IReadOnlyPlayerBackpackModel model = backpack != null ? backpack.Backpack : null;
            if (model == _localBackpack)
                return;

            UnbindLocalBackpack();
            _localBackpack = model;
            if (_localBackpack != null)
                _localBackpack.OnChanged += OnBalanceChanged;

            OnBalanceChanged();
        }

        private void UnbindLocalBackpack() {
            if (_localBackpack != null)
                _localBackpack.OnChanged -= OnBalanceChanged;

            _localBackpack = null;
        }

        private void OnBuyClicked(int index) =>
            _shopPurchaseRequestEventClass.InvokePurchaseRequested(index);

        private void OnCloseClicked() =>
            _shopModel.Close();

        private static ShopTabSection SectionOf(ShopTabDefinition tab) {
            if (tab.ShowsCrew)
                return ShopTabSection.Crew;

            if (tab.Tree != null)
                return ShopTabSection.Tree;

            return tab.ShowsSale ? ShopTabSection.Sale : ShopTabSection.Items;
        }

        private void OnSaleOfferChanged() {
            IReadOnlyList<ShopSaleOffer> offers = _shopSaleOfferModel.Offers;
            List<ShopSaleDisplay> displays = new(offers.Count);
            foreach (ShopSaleOffer offer in offers)
                displays.Add(new ShopSaleDisplay(
                    offer.SocketId,
                    offer.ModuleName,
                    offer.ModuleType,
                    offer.IsBoughtHere ? SALE_BOUGHT_HERE : SALE_ELSEWHERE,
                    offer.HasOccupant ? SALE_OCCUPIED : string.Empty,
                    string.Format(PRICE_FORMAT, offer.Price),
                    offer.Icon));

            View.SetSaleOffers(displays);
        }

        private void OnSellClicked(string socketId) =>
            _shopSaleRequestEventClass.InvokeSaleRequested(socketId);
    }
}
