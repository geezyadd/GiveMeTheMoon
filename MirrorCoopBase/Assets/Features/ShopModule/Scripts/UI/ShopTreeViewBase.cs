using System;
using System.Collections.Generic;
using Features.MvpModule;

namespace Features.ShopModule.Scripts.UI {
    public abstract class ShopTreeViewBase : ViewBehaviour {
        public event Action<int> OnNodeClicked;
        public event Action<int> OnNodePointed;

        // Stands the nodes of another tree; SetNodes then fills them, in the same order.
        public abstract void SetPlaces(IReadOnlyList<ShopTreeNodePlace> places);
        public abstract void SetNodes(IReadOnlyList<ShopTreeNodeDisplay> nodes);

        protected void InvokeNodeClicked(int index) =>
            OnNodeClicked?.Invoke(index);

        protected void InvokeNodePointed(int index) =>
            OnNodePointed?.Invoke(index);
    }
}
