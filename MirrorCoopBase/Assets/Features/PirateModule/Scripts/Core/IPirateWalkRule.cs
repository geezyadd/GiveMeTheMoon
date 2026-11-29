using System.Collections.Generic;
using UnityEngine;

namespace Features.PirateModule.Core {
    public interface IPirateWalkRule {
        // A random walk point other than the current one (the only point when there is one); -1 for no points.
        int PickNext(int currentIndex, int pointCount, System.Random random);

        // The point nearest to the position, -1 for no points.
        int FindNearest(IReadOnlyList<Vector3> points, Vector3 position);

        // Whether the walker stands at the target: the flat distance only, so a step or a slope does not matter.
        bool HasArrived(Vector3 position, Vector3 target, float arriveDistance);

        // A random rest between the shortest and the longest, seconds.
        float PickRestSeconds(float minSeconds, float maxSeconds, System.Random random);
    }
}
