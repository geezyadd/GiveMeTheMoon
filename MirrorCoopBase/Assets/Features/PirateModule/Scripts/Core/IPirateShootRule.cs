using UnityEngine;

namespace Features.PirateModule.Core {
    public interface IPirateShootRule {
        // Whether a pirate fires now: the target is in range, nothing of the world hides it and the pause is over.
        bool ShouldFire(float distance, float range, bool isVisible, double now, double nextShotAt);

        // When the next shot may come after one fired now: a random pause between the shortest and the longest, seconds.
        double PickNextShotAt(double now, float minPauseSeconds, float maxPauseSeconds, System.Random random);

        // The shot's direction: the line to the target turned by a random angle up to the spread, any way around it.
        Vector3 Spread(Vector3 direction, float spreadDegrees, System.Random random);
    }
}
