using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Features.ShopModule.Scripts.UI {
    // Tabs on the left, the open tab's items (or the crew buy-back) on the right.
    public sealed class ShopView : ShopViewBase {
        [SerializeField] private ShopTabButton _tabTemplate;
        [SerializeField] private RectTransform _tabParent;
        [SerializeField] private ShopItemRow _rowTemplate;
        [SerializeField] private RectTransform _content;
        [SerializeField] private ScrollRect _itemsScroll;
        [SerializeField] private GameObject _crewSection;
        [SerializeField] private Button _closeButton;

        private readonly List<ShopTabButton> _tabs = new();
        private readonly List<ShopItemRow> _rows = new();
        private readonly List<int> _rowTabs = new();

        protected override void OnEnable() {
            base.OnEnable();
            _closeButton.onClick.AddListener(OnCloseButtonClicked);
        }

        protected override void OnDisable() {
            _closeButton.onClick.RemoveListener(OnCloseButtonClicked);
            base.OnDisable();
        }

        public override void DisposeView() {
            foreach (ShopItemRow row in _rows)
                row.OnBuyClicked -= OnRowBuyClicked;
            foreach (ShopTabButton tab in _tabs)
                tab.OnClicked -= OnTabButtonClicked;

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

        public override void SetItems(IReadOnlyList<ShopItemDisplay> items) {
            _rowTemplate.gameObject.SetActive(false);
            for (int i = 0; i < items.Count; i++) {
                ShopItemRow row = Instantiate(_rowTemplate, _content);
                row.Bind(i, items[i]);
                row.OnBuyClicked += OnRowBuyClicked;
                _rows.Add(row);
                _rowTabs.Add(items[i].TabIndex);
            }
        }

        public override void SetItemAffordable(int index, bool isAffordable) =>
            _rows[index].SetAffordable(isAffordable);

        public override void ShowTab(int tabIndex, bool showsCrew) {
            for (int i = 0; i < _tabs.Count; i++)
                _tabs[i].SetSelected(i == tabIndex);

            for (int i = 0; i < _rows.Count; i++)
                _rows[i].gameObject.SetActive(showsCrew == false && _rowTabs[i] == tabIndex);

            _itemsScroll.gameObject.SetActive(showsCrew == false);
            _crewSection.SetActive(showsCrew);
            _itemsScroll.verticalNormalizedPosition = 1f;
        }

        private void OnTabButtonClicked(int index) =>
            InvokeTabClicked(index);

        private void OnRowBuyClicked(int index) =>
            InvokeBuyClicked(index);

        private void OnCloseButtonClicked() =>
            InvokeCloseClicked();
    }
}
