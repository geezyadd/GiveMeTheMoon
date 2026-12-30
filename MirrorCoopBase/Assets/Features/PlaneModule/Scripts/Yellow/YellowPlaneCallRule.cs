using System.Collections.Generic;
using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // Whether the yellow plane comes past the shop now.
    public static class YellowPlaneCallRule {
        // offered: how many cartridges its notes have told of so far; experience: the whole crew's; needed: for each cartridge, for a crew of
        // one; crewFactor: how many times more this crew needs.
        public static bool IsNextDue(int offered, bool isOneOnIsland, int experience, IReadOnlyList<int> needed, float crewFactor) =>
            isOneOnIsland == false && offered < needed.Count && experience >= Mathf.RoundToInt(needed[offered] * crewFactor);
    }
}
