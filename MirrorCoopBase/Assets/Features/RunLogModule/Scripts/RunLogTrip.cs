using UnityEngine;

namespace Features.RunLogModule {
    // One way out from the platform and back: how long, how far, the least air left.
    public struct RunLogTrip {
        public bool IsOn { get; private set; }
        public float Seconds { get; private set; }
        public float Farthest { get; private set; }
        public float LeastAir { get; private set; }
        public long WorthAtStart { get; private set; }

        public static RunLogTrip Begin(long worth) =>
            new() { IsOn = true, LeastAir = float.PositiveInfinity, WorthAtStart = worth };

        public void Step(float deltaTime, float distance, float air) {
            Seconds += deltaTime;
            Farthest = Mathf.Max(Farthest, distance);
            LeastAir = Mathf.Min(LeastAir, air);
        }
    }
}
