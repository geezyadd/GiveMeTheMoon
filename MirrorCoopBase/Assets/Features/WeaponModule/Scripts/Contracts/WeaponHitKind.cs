namespace Features.WeaponModule.Contracts {
    // What a hit does to the spot it strikes, as the shooter is shown it.
    public enum WeaponHitKind {
        // The target takes no damage at all.
        None = 0,
        Plain = 1,
        // A spot that breaks much faster than the rest (a rock's vein).
        WeakSpot = 2
    }
}
