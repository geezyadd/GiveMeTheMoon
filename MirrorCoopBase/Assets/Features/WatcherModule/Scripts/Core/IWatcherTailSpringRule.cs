using UnityEngine;

namespace Features.WatcherModule.Core {
    public interface IWatcherTailSpringRule {
        public void Step(ref Vector3 tip, ref Vector3 velocity, Vector3 rest, in WatcherTailSpringLimits limits, float deltaTime);
    }
}
