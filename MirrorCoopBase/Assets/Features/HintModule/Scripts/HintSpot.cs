namespace Features.HintModule {
    // Where a hint is shown. The catalog stores the numbers.
    public enum HintSpot {
        // The corner of the screen.
        Corner = 0,
        // By the object it is about, if that has a place for it (InteractionHint.Place), otherwise in the corner.
        ByObject = 1
    }
}
