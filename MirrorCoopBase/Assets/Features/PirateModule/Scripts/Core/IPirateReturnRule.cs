using UnityEngine;

namespace Features.PirateModule.Core {
    public interface IPirateReturnRule {
        // Where a pirate flying to an island pushes now (unit length, world axes). The island's rock right above it (a ray
        // up): out sideways from under the island. Its rock right below (a ray down): straight to the target. Neither
        // (beside it): up above its top first, then over at that height. Zero at the target.
        Vector3 Steer(Bounds island, Vector3 position, Vector3 target, bool isRockAbove, bool isRockBelow, float clearance);
    }
}
