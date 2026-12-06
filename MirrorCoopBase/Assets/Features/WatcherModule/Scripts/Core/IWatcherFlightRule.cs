using UnityEngine;

namespace Features.WatcherModule.Core {
    public interface IWatcherFlightRule {
        public Vector3 Steer(Vector3 velocity, Vector3 toTarget, bool isGoal, float weavePhase, in WatcherSteeringLimits limits, float deltaTime);
        public Quaternion Face(Quaternion current, Vector3 forward, in WatcherFacingLimits limits, float deltaTime);
    }
}
