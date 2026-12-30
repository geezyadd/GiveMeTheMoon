using System.Collections.Generic;

namespace Features.PlaneModule.Yellow {
    // Whether the yellow plane comes past the shop now.
    public static class YellowPlaneCallRule {
        // offered: how many cartridges its notes have told of so far; experience: of the player who has the most; needed: for each cartridge.
        public static bool IsNextDue(int offered, bool isOneOnIsland, int experience, IReadOnlyList<int> needed) =>
            isOneOnIsland == false && offered < needed.Count && experience >= needed[offered];
    }
}
