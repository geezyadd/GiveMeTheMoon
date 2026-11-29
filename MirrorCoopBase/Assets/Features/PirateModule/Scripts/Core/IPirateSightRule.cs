using System.Collections.Generic;
using UnityEngine;

namespace Features.PirateModule.Core {
    public interface IPirateSightRule {
        // The nearest of the targets within the distance of the watcher (3D distance), or false when none is that close.
        bool TryFindNearest(IReadOnlyList<Vector3> targets, Vector3 watcher, float maxDistance, out int index);
    }
}
