namespace Features.ShopModule.Scripts.Core {
    public enum ShopTreeNodeState {
        // Something before it is not bought yet.
        Locked,
        // The crew's level does not open it yet, or its blueprint is not found: the shop does not show it.
        Hidden,
        Open,
        Bought
    }
}
