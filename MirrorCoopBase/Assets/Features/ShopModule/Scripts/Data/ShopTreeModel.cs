using System;
using Features.ShopModule.Scripts.Configurations;

namespace Features.ShopModule.Scripts.Data {
    // The tree of the shop tab that is open, null on a tab without one.
    public sealed class ShopTreeModel {
        public ShopTreeDefinition Tree { get; private set; }

        public event Action OnTreeChanged;

        public void Show(ShopTreeDefinition tree) {
            if (Tree == tree)
                return;

            Tree = tree;
            OnTreeChanged?.Invoke();
        }
    }
}
