using System;
using System.Collections.Generic;
using Features.MvpModule;

namespace Features.ShopModule.Scripts.UI {
    public abstract class ShopViewBase : ViewBehaviour {
        public event Action<int> OnBuyClicked;
        public event Action<int> OnTabClicked;
        public event Action OnCloseClicked;
        public event Action<string> OnSellClicked;
        public event Action OnOpenAllClicked;

        public abstract void SetTabs(IReadOnlyList<string> titles);
        public abstract void SetItems(IReadOnlyList<ShopItemDisplay> items);
        // Shows the entry anew in its row (an upgrade after its level was bought).
        public abstract void SetItem(int index, ShopItemDisplay item);
        public abstract void SetItemAffordable(int index, bool isAffordable);
        // Lists the tab's items; a crew tab shows the buy-back section, a sale tab the ship's modules instead.
        public abstract void ShowTab(int tabIndex, ShopTabSection section);
        // The sale tab's rows: the modules installed on the ship (socket id on each row's Sell button).
        public abstract void SetSaleOffers(IReadOnlyList<ShopSaleDisplay> offers);

        // The test button that opens the whole stock.
        public abstract void SetOpenAllShown(bool isShown);

        protected void InvokeBuyClicked(int index) =>
            OnBuyClicked?.Invoke(index);

        protected void InvokeTabClicked(int index) =>
            OnTabClicked?.Invoke(index);

        protected void InvokeCloseClicked() =>
            OnCloseClicked?.Invoke();

        protected void InvokeSellClicked(string socketId) =>
            OnSellClicked?.Invoke(socketId);

        protected void InvokeOpenAllClicked() =>
            OnOpenAllClicked?.Invoke();
    }
}
