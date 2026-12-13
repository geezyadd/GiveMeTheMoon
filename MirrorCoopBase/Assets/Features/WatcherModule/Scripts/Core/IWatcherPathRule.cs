namespace Features.WatcherModule.Core {
    public interface IWatcherPathRule {
        public WatcherWaypoint NextWaypoint(UnityEngine.Vector3 position, UnityEngine.Vector3 goal, in WatcherHullObstacle hull, float margin, float clearance);
    }
}
