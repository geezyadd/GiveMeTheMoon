using System.Collections.Generic;

namespace Features.PirateModule.Core {
    public interface IPirateSpawnPointRule {
        // Indices of `count` different points out of `pointCount`, in random order.
        IReadOnlyList<int> PickDistinct(int count, int pointCount, System.Random random);
    }
}
