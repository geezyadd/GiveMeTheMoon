using System;
using System.Collections.Generic;
using Features.MvpModule;

namespace Features.ShopModule.Scripts.UI {
    public abstract class ShopViewBase : ViewBehaviour {
        public event Action<int> OnBuyClicked;
        public event Action<int> OnTabClicked;
        public event Action OnCloseClicked;

        public abstract void SetTabs(IReadOnlyList<string> titles);
        public abstract void SetItems(IReadOnlyList<ShopItemDisplay> items);
        public abstract void SetItemAffordable(int index, bool isAffordable);
        // Lists the tab's items; a crew tab shows the buy-back section instead.
        public abstract void ShowTab(int tabIndex, bool showsCrew);

        protected void InvokeBuyClicked(int index) =>
            OnBuyClicked?.Invoke(index);

        protected void InvokeTabClicked(int index) =>
            OnTabClicked?.Invoke(index);

        protected void InvokeCloseClicked() =>
            OnCloseClicked?.Invoke();
    }
}
