using System.Collections.Generic;

namespace Features.PirateModule.Core {
    public interface IPiratePatrolRule {
        // The next island of a pirate's patrol: a random one other than its current that no other pirate stands on or
        // flies to; when every other island is taken, any other than its current; -1 when there is no other island.
        int PickNextIsland(int currentIndex, IReadOnlyList<bool> takenByOthers, System.Random random);
    }
}
