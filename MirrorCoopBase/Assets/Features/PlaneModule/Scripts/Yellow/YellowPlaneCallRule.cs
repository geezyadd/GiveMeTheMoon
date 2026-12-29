namespace Features.PlaneModule.Yellow {
    // Whether the yellow plane comes past the shop now.
    public static class YellowPlaneCallRule {
        // offered: how many cartridges it has brought so far; share: how far the most upgraded player is.
        public static bool IsNextDue(int offered, int cartridges, bool isOneOnIsland, float share, YellowPlaneCallSettings settings) =>
            isOneOnIsland == false && offered < cartridges && offered < settings.Shares.Count && share >= settings.Shares[offered];

        // The first time it only leaves its note, long before the first cartridge.
        public static bool IsIntroDue(int offered, float share, YellowPlaneCallSettings settings) =>
            offered == 0 && share >= settings.IntroShare;

        // The first flight that takes the crew: at its share, but never right on the heels of the one with the note.
        public static bool IsFirstDue(int cartridges, float share, float secondsGone, YellowPlaneCallSettings settings) =>
            IsNextDue(0, cartridges, false, share, settings) && secondsGone >= settings.AfterIntroSeconds;

        // Nobody has fetched the one that is there.
        public static bool IsAgainDue(bool isOneOnIsland, float secondsGone, YellowPlaneCallSettings settings) =>
            isOneOnIsland && secondsGone >= settings.AgainSeconds;
    }
}
