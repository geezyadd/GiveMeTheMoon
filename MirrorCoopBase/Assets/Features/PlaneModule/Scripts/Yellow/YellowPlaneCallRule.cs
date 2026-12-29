namespace Features.PlaneModule.Yellow {
    // Whether the yellow plane comes past the shop now.
    public static class YellowPlaneCallRule {
        // offered: how many cartridges it has brought so far; share: how far the most upgraded player is.
        public static bool IsNextDue(int offered, int cartridges, bool isOneOnIsland, float share, YellowPlaneCallSettings settings) =>
            isOneOnIsland == false && offered < cartridges && offered < settings.Shares.Count && share >= settings.Shares[offered];

        // The first time it only leaves its note; the flight that takes the crew comes a while after that.
        public static bool IsAfterIntroDue(int offered, float secondsGone, YellowPlaneCallSettings settings) =>
            offered == 0 && secondsGone >= settings.AfterIntroSeconds;

        // Nobody has fetched the one that is there.
        public static bool IsAgainDue(bool isOneOnIsland, float secondsGone, YellowPlaneCallSettings settings) =>
            isOneOnIsland && secondsGone >= settings.AgainSeconds;
    }
}
