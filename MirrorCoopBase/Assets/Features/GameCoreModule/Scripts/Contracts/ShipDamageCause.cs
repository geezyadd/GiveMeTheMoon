namespace Features.GameCoreModule.Contracts {
    public enum ShipDamageCause {
        None = 0,
        Debug = 1,
        Collision = 2,
        // An open hull breach slowly losing HP.
        HullLeak = 3,
        // A meteor of the director's meteor shower.
        Meteor = 4,
        // A watcher of the director's parcel thieves gnawing a hull edge.
        Gnaw = 5
    }
}
