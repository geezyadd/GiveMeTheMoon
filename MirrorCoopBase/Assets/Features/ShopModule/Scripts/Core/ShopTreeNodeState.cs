namespace Features.ShopModule.Scripts.Core {
    public enum ShopTreeNodeState {
        // Something before it is not bought yet.
        Locked,
        // Its rock tier is not open yet: the shop does not show it.
        Hidden,
        Open,
        Bought
    }
}
