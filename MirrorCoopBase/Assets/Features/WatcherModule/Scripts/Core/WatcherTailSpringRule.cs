using UnityEngine;

namespace Features.WatcherModule.Core {
    // The tail tip's damped spring toward its rest place on the body, in whatever space the caller keeps it (the
    // watcher's parent: the ship). It swings behind turns and dashes and never trails farther than the max lag, so the
    // tail can bend but not stretch.
    public sealed class WatcherTailSpringRule : IWatcherTailSpringRule {
        public void Step(ref Vector3 tip, ref Vector3 velocity, Vector3 rest, in WatcherTailSpringLimits limits, float deltaTime) {
            Vector3 acceleration = (rest - tip) * limits.Stiffness - velocity * limits.Damping;
            velocity += acceleration * deltaTime;
            tip += velocity * deltaTime;
            Vector3 lag = tip - rest;
            if (lag.sqrMagnitude <= limits.MaxLag * limits.MaxLag)
                return;

            tip = rest + lag.normalized * limits.MaxLag;
            velocity -= Vector3.Project(velocity, lag);
        }
    }
}
