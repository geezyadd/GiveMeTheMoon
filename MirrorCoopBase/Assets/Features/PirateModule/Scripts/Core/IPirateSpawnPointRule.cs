using System.Collections.Generic;

namespace Features.PirateModule.Core {
    public interface IPirateSpawnPointRule {
        // Indices of `count` different points out of `pointCount`, in random order.
        IReadOnlyList<int> PickDistinct(int count, int pointCount, System.Random random);

        // A random one of the points marked usable (free and seen by nobody), -1 when none is.
        int PickUsable(IReadOnlyList<bool> usable, System.Random random);
    }
}
