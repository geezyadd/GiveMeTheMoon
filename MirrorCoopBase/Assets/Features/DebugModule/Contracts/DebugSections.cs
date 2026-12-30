namespace Features.DebugModule.Contracts {
    // The debug window's section titles, shared so two modules adding to one section use the same name.
    public static class DebugSections {
        public const string SHIP = "Ship";
        public const string ROCKS = "Rocks";
        public const string WEAPONS = "Weapons";
        public const string PLAYER = "Player";
        public const string SHOP = "Shop";
        public const string VIEW = "View";
        public const string NETWORK = "Network";
        public const string EXPLOSIONS = "Explosions";
        public const string CONSTELLATIONS = "Constellations";
        public const string HINT_CHART = "Hint chart";
        public const string DANGER = "Danger";
        public const string DIRECTOR = "Director";
        // The only sections the panel shows (since 2026-12-20): the values to feel the progression with, and the free flight. The actions of
        // the others stay registered for the tests; add a section here to see it again.
        public const string UPGRADES = "Upgrades";
        public const string FLIGHT = "Flight";
        // Straight to a later part of the dive.
        public const string SECTORS = "Sectors";

        public static bool IsShown(string section) =>
            section == UPGRADES || section == FLIGHT || section == SECTORS;
    }
}
