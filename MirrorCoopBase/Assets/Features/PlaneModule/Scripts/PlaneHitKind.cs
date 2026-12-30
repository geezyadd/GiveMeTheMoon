namespace Features.PlaneModule {
    public enum PlaneHitKind {
        // The plane slides along it.
        Scrape,
        // Something small: the plane goes on through it, the wing on that side pays.
        Smash,
        // Something big caught a wing: the wing is gone at once.
        BreakWing,
        // The plane itself flew into something big.
        Crash
    }
}
