using System;
using System.Collections.Generic;

namespace Features.PirateModule.Core {
    // Picks where the pirates appear: every pirate at its own walk point, the points shuffled so the island does not
    // look the same each time.
    public sealed class PirateSpawnPointRule : IPirateSpawnPointRule {
        public IReadOnlyList<int> PickDistinct(int count, int pointCount, Random random) {
            if (count < 0)
                throw new ArgumentOutOfRangeException(nameof(count), count, "The pirate count cannot be negative.");
            if (count > pointCount)
                throw new ArgumentOutOfRangeException(nameof(count), count,
                    "More pirates than walk points (" + pointCount + "): each pirate needs its own point.");

            int[] indices = new int[pointCount];
            for (int i = 0; i < pointCount; i++)
                indices[i] = i;

            // A partial Fisher-Yates shuffle: the first `count` slots get distinct random points.
            for (int i = 0; i < count; i++) {
                int pick = random.Next(i, pointCount);
                (indices[i], indices[pick]) = (indices[pick], indices[i]);
            }

            int[] picked = new int[count];
            Array.Copy(indices, picked, count);
            return picked;
        }

        public int PickUsable(IReadOnlyList<bool> usable, Random random) {
            int usableCount = 0;
            for (int i = 0; i < usable.Count; i++)
                if (usable[i])
                    usableCount++;

            if (usableCount == 0)
                return -1;

            int pick = random.Next(usableCount);
            for (int i = 0; i < usable.Count; i++) {
                if (usable[i] == false)
                    continue;
                if (pick == 0)
                    return i;
                pick--;
            }

            return -1;
        }
    }
}
