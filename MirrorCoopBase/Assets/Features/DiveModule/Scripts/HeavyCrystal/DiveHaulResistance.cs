using UnityEngine;

namespace Features.DiveModule {
    // What holds a heavy crystal back in open space: a constant force against its move, like friction, on top of its
    // drift's damping. One player pulls barely harder than it, so what a second one adds goes almost whole into speed.
    public static class DiveHaulResistance {
        public static Vector3 Step(Vector3 velocity, float resistance, float mass, float deltaTime) =>
            Vector3.MoveTowards(velocity, Vector3.zero, resistance / mass * deltaTime);
    }
}
