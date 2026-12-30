namespace Features.ShopModule.Scripts.Core {
    public enum ShopTreeNodeState {
        // Something before it is not bought yet, or it is a goal the crew's level does not open yet.
        Locked,
        // The crew's level does not open it yet, its blueprint is not found, or what it is hidden until is not bought: the shop does not show it.
        Hidden,
        Open,
        Bought
    }
}
