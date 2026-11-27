using UnityEngine;

namespace Features.PirateModule.Core {
    public interface IPirateReturnRule {
        // Where a pirate drifting near its island pushes now (unit length, world axes): from under the island out past
        // its edge, beside it up above its top, above it to the target. Zero at the target.
        Vector3 Steer(Bounds island, Vector3 position, Vector3 target, float clearance, float edgeMargin);
    }
}
