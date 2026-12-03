namespace Features.PoiFakeCardsModule.Core {
    // What a server step did to the telescope player's lock: nothing, locked a new sitter in (the dome closes) or let
    // the locked one go (the dome opens).
    public enum PoiFakeCardsLockChange {
        None = 0,
        Closed = 1,
        Opened = 2
    }
}
