namespace Features.WatcherModule.Core {
    // What a watcher knows about the parcel when it decides whether to go for it.
    public readonly struct WatcherStealSituation {
        // The contract's parcel exists and is on board (taken at its point, not delivered yet).
        public bool IsParcelOnBoard { get; }
        // Nobody holds it: no player's hand, no other watcher's claws.
        public bool IsParcelFree { get; }
        // It lies on the deck (not drifting overboard).
        public bool IsParcelOnDeck { get; }
        // Another watcher already goes for it.
        public bool IsClaimedByOther { get; }
        public float SecondsSinceSwarm { get; }
        public float StealDelaySeconds { get; }

        public WatcherStealSituation(bool isParcelOnBoard, bool isParcelFree, bool isParcelOnDeck, bool isClaimedByOther,
                                     float secondsSinceSwarm, float stealDelaySeconds) {
            IsParcelOnBoard = isParcelOnBoard;
            IsParcelFree = isParcelFree;
            IsParcelOnDeck = isParcelOnDeck;
            IsClaimedByOther = isClaimedByOther;
            SecondsSinceSwarm = secondsSinceSwarm;
            StealDelaySeconds = stealDelaySeconds;
        }
    }
}
