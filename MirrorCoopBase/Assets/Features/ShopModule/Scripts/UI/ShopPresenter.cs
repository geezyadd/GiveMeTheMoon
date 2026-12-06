using System.Collections.Generic;
using Features.HandWeaponModule.Scripts;
using Features.MvpModule;
using Features.ShipDamageModule.Scripts.Repair;
using Features.ShipModule.Scripts;
using Features.ShopModule.Scripts.Configurations;
using Features.ShopModule.Scripts.Core;
using Features.ShopModule.Scripts.Data;
using Features.ShopModule.Scripts.Generated;

namespace Features.ShopModule.Scripts.UI {
    public sealed class ShopPresenter : PresenterBehaviour<ShopViewBase> {
        private const string MODULE_TYPE_FORMAT = "Module: {0}";
        private const string TOOL_TYPE_FORMAT = "Tool: repairs {0}";
        private const string HAND_WEAPON_TYPE = "Hand weapon";
        private const string HAND_WEAPON_STATS_FORMAT = "Damage {0:0.##}   One shot every {1:0.#} s   Range {2:0} m";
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
        private readonly ShopSaleOfferModel _shopSaleOfferModel;
        private readonly ShopSaleRequestEventClass _shopSaleRequestEventClass;

        public ShopPresenter(
            ShopCatalog shopCatalog,
            IReadOnlyWalletModel walletModel,
            IShopItemStatsService shopItemStatsService,
            IShopPurchaseService shopPurchaseService,
            ShopPurchaseRequestEventClass shopPurchaseRequestEventClass,
            ShopModel shopModel,
            ShopSaleOfferModel shopSaleOfferModel,
            ShopSaleRequestEventClass shopSaleRequestEventClass) {
            _shopSaleOfferModel = shopSaleOfferModel;
            _shopSaleRequestEventClass = shopSaleRequestEventClass;
            _shopCatalog = shopCatalog;
            _walletModel = walletModel;
            _shopItemStatsService = shopItemStatsService;
            _shopPurchaseService = shopPurchaseService;
            _shopPurchaseRequestEventClass = shopPurchaseRequestEventClass;
            _shopModel = shopModel;
        }

        protected override void OnViewSet() {
            View.SetTabs(CreateTabTitles());
            View.SetItems(CreateDisplays());
            View.OnBuyClicked += OnBuyClicked;
            View.OnTabClicked += OnTabClicked;
            View.OnCloseClicked += OnCloseClicked;
            View.OnSellClicked += OnSellClicked;
            _walletModel.OnBalanceChanged += OnBalanceChanged;
            _shopSaleOfferModel.OnChanged += OnSaleOfferChanged;
            OnBalanceChanged();
            OnSaleOfferChanged();
            OnTabClicked(0);
        }

        protected override void OnDisposed() {
            View.OnBuyClicked -= OnBuyClicked;
            View.OnTabClicked -= OnTabClicked;
            View.OnCloseClicked -= OnCloseClicked;
            View.OnSellClicked -= OnSellClicked;
            _walletModel.OnBalanceChanged -= OnBalanceChanged;
            _shopSaleOfferModel.OnChanged -= OnSaleOfferChanged;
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
                    _shopCatalog.TabOfHandWeapons(),
                    handWeapon.Price));

            return displays;
        }

        private IReadOnlyList<string> CreateTabTitles() {
            List<string> titles = new(_shopCatalog.Tabs.Count);
            foreach (ShopTabDefinition tab in _shopCatalog.Tabs)
                titles.Add(tab.Title);
            return titles;
        }

        private void OnTabClicked(int index) {
            if (index < 0 || index >= _shopCatalog.Tabs.Count)
                return;

            View.ShowTab(index, SectionOf(_shopCatalog.Tabs[index]));
        }

        private void OnBalanceChanged() {
            for (int i = 0; i < _shopCatalog.EntryCount; i++)
                View.SetItemAffordable(i, _shopPurchaseService.CanAfford(_walletModel.Balance, i));
        }

        private void OnBuyClicked(int index) =>
            _shopPurchaseRequestEventClass.InvokePurchaseRequested(index);

        private void OnCloseClicked() =>
            _shopModel.Close();

        private static ShopTabSection SectionOf(ShopTabDefinition tab) {
            if (tab.ShowsCrew)
                return ShopTabSection.Crew;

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
