using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Features.ShopModule.Scripts.UI {
    // Tabs in a row on top, under them the open tab's items (or the crew buy-back, the ship's modules for sale, a tree).
    public sealed class ShopView : ShopViewBase {
        [SerializeField] private ShopTabButton _tabTemplate;
        [SerializeField] private RectTransform _tabParent;
        [SerializeField] private ShopItemRow _rowTemplate;
        [SerializeField] private RectTransform _content;
        [SerializeField] private ScrollRect _itemsScroll;
        [SerializeField] private GameObject _crewSection;
        [SerializeField] private GameObject _treeSection;
        [SerializeField] private Button _closeButton;
        [Tooltip("Opens the whole stock, for tests; hidden in release builds.")]
        [SerializeField] private Button _openAllButton;
        [Header("Sale tab")]
        [Tooltip("Shown on the sale tab when the ship has no module to sell.")]
        [SerializeField] private GameObject _saleEmptyNote;

        private const string SELL_LABEL = "Sell";

        private readonly List<ShopTabButton> _tabs = new();
        private readonly List<ShopItemRow> _rows = new();
        private readonly List<int> _rowTabs = new();
        private readonly List<ShopItemRow> _saleRows = new();
        private readonly List<string> _saleSocketIds = new();
        private ShopTabSection _section;

        protected override void OnEnable() {
            base.OnEnable();
            _closeButton.onClick.AddListener(OnCloseButtonClicked);
            _openAllButton.onClick.AddListener(OnOpenAllButtonClicked);
        }

        protected override void OnDisable() {
            _closeButton.onClick.RemoveListener(OnCloseButtonClicked);
            _openAllButton.onClick.RemoveListener(OnOpenAllButtonClicked);
            base.OnDisable();
        }

        public override void DisposeView() {
            foreach (ShopItemRow row in _rows)
                row.OnBuyClicked -= OnRowBuyClicked;
            foreach (ShopTabButton tab in _tabs)
                tab.OnClicked -= OnTabButtonClicked;
            ClearSaleRows();

            base.DisposeView();
        }

        public override void SetTabs(IReadOnlyList<string> titles) {
            _tabTemplate.gameObject.SetActive(false);
            for (int i = 0; i < titles.Count; i++) {
                ShopTabButton tab = Instantiate(_tabTemplate, _tabParent);
                tab.gameObject.SetActive(true);
                tab.Bind(i, titles[i]);
                tab.OnClicked += OnTabButtonClicked;
                _tabs.Add(tab);
            }
        }

        // Rows keep their catalog entry index for the purchase, but stand in the list from the cheapest up.
        public override void SetItems(IReadOnlyList<ShopItemDisplay> items) {
            _rowTemplate.gameObject.SetActive(false);
            for (int i = 0; i < items.Count; i++) {
                ShopItemRow row = Instantiate(_rowTemplate, _content);
                row.Bind(i, items[i]);
                row.OnBuyClicked += OnRowBuyClicked;
                _rows.Add(row);
                _rowTabs.Add(items[i].TabIndex);
            }

            List<int> order = new(items.Count);
            for (int i = 0; i < items.Count; i++)
                order.Add(i);
            order.Sort((a, b) => items[a].PriceValue != items[b].PriceValue ? items[a].PriceValue.CompareTo(items[b].PriceValue) : a.CompareTo(b));
            foreach (int index in order)
                _rows[index].transform.SetAsLastSibling();
        }

        public override void SetItem(int index, ShopItemDisplay item) =>
            _rows[index].Bind(index, item);

        public override void SetItemAffordable(int index, bool isAffordable) =>
            _rows[index].SetAffordable(isAffordable);

        public override void ShowTab(int tabIndex, ShopTabSection section) {
            _section = section;
            for (int i = 0; i < _tabs.Count; i++)
                _tabs[i].SetSelected(i == tabIndex);

            for (int i = 0; i < _rows.Count; i++)
                _rows[i].gameObject.SetActive(section == ShopTabSection.Items && _rowTabs[i] == tabIndex);

            ShowSaleRows();
            _itemsScroll.gameObject.SetActive(section != ShopTabSection.Crew && section != ShopTabSection.Tree);
            _crewSection.SetActive(section == ShopTabSection.Crew);
            _treeSection.SetActive(section == ShopTabSection.Tree);
            _itemsScroll.verticalNormalizedPosition = 1f;
        }

        // Rebuilt whenever the offers change (a module installed, removed, sold, or someone sat down at one).
        public override void SetSaleOffers(IReadOnlyList<ShopSaleDisplay> offers) {
            ClearSaleRows();
            for (int i = 0; i < offers.Count; i++) {
                ShopItemRow row = Instantiate(_rowTemplate, _content);
                row.Bind(i, offers[i].Item);
                row.SetActionLabel(SELL_LABEL);
                row.SetAffordable(true);
                row.OnBuyClicked += OnSaleRowClicked;
                _saleRows.Add(row);
                _saleSocketIds.Add(offers[i].SocketId);
            }

            ShowSaleRows();
        }

        public override void SetOpenAllShown(bool isShown) =>
            _openAllButton.gameObject.SetActive(isShown);

        private void ShowSaleRows() {
            bool isSale = _section == ShopTabSection.Sale;
            foreach (ShopItemRow row in _saleRows)
                row.gameObject.SetActive(isSale);
            _saleEmptyNote.SetActive(isSale && _saleRows.Count == 0);
        }

        private void ClearSaleRows() {
            foreach (ShopItemRow row in _saleRows) {
                row.OnBuyClicked -= OnSaleRowClicked;
                Destroy(row.gameObject);
            }

            _saleRows.Clear();
            _saleSocketIds.Clear();
        }

        private void OnSaleRowClicked(int index) {
            if (index >= 0 && index < _saleSocketIds.Count)
                InvokeSellClicked(_saleSocketIds[index]);
        }

        private void OnTabButtonClicked(int index) =>
            InvokeTabClicked(index);

        private void OnRowBuyClicked(int index) =>
            InvokeBuyClicked(index);

        private void OnCloseButtonClicked() =>
            InvokeCloseClicked();

        private void OnOpenAllButtonClicked() =>
            InvokeOpenAllClicked();
    }
}
