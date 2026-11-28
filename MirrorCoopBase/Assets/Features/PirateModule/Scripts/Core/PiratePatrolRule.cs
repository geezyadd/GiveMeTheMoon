using System.Collections.Generic;

namespace Features.PirateModule.Core {
    // Where a patrolling pirate goes next: the pirates spread over the islands instead of flying together.
    public sealed class PiratePatrolRule : IPiratePatrolRule {
        public int PickNextIsland(int currentIndex, IReadOnlyList<bool> takenByOthers, System.Random random) {
            int free = PickAmong(currentIndex, takenByOthers, true, random);
            return free >= 0 ? free : PickAmong(currentIndex, takenByOthers, false, random);
        }

        private static int PickAmong(int currentIndex, IReadOnlyList<bool> takenByOthers, bool onlyFree, System.Random random) {
            int count = 0;
            for (int i = 0; i < takenByOthers.Count; i++)
                if (IsCandidate(i, currentIndex, takenByOthers, onlyFree))
                    count++;

            if (count == 0)
                return -1;

            int pick = random.Next(count);
            for (int i = 0; i < takenByOthers.Count; i++) {
                if (IsCandidate(i, currentIndex, takenByOthers, onlyFree) == false)
                    continue;
                if (pick == 0)
                    return i;
                pick--;
            }

            return -1;
        }

        private static bool IsCandidate(int index, int currentIndex, IReadOnlyList<bool> takenByOthers, bool onlyFree) =>
            index != currentIndex && (onlyFree == false || takenByOthers[index] == false);
    }
}
