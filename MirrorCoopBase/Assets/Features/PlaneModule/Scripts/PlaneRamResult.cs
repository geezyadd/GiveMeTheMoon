namespace Features.PlaneModule {
    public enum PlaneRamResult {
        // Not a ram: the hit is a usual one.
        None,
        // It breaks and the plane flies on through it.
        Break,
        // It cannot break: it flies out of the way and the plane flies on.
        Knock,
        // It stays whole and the plane goes round it.
        Slide
    }
}
