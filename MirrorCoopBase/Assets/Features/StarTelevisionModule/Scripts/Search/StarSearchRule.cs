using System.Collections.Generic;

namespace Features.StarTelevisionModule.Search {
    // How many constellations there are to find and who looks for which.
    public static class StarSearchRule {
        // As many as players. Once somebody has begun, it does not grow; whoever leaves takes a constellation nobody has found with them.
        public static int WantedCount(int count, int found, int players, int most, bool isBegun) {
            int wanted = System.Math.Max(1, System.Math.Min(players, most));
            if (isBegun)
                wanted = System.Math.Min(count, wanted);

            return System.Math.Max(found, wanted);
        }

        // One that is not found and nobody looks for; if there is none, one somebody else looks for; null when all are found.
        public static string PickFor(IReadOnlyList<StarSearchEntry> entries, IReadOnlyCollection<string> taken) {
            string shared = null;
            foreach (StarSearchEntry entry in entries) {
                if (entry.IsFound)
                    continue;
                if (Contains(taken, entry.ConstellationId) == false)
                    return entry.ConstellationId;

                shared ??= entry.ConstellationId;
            }

            return shared;
        }

        private static bool Contains(IEnumerable<string> ids, string wanted) {
            foreach (string id in ids)
                if (id == wanted)
                    return true;

            return false;
        }
    }
}
