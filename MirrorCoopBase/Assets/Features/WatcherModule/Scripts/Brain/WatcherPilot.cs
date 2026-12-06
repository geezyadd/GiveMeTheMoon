using Features.WatcherModule.Configuration;
using Features.WatcherModule.Core;
using UnityEngine;

namespace Features.WatcherModule.Brain {
    // Flies one watcher toward a goal around the hull (never through it): the path rule gives the next point, the
    // motor flies there smoothly. Shared by the tree's flying nodes.
    public sealed class WatcherPilot {
        private readonly WatcherBrainBody _body;
        private readonly IWatcherPathRule _watcherPathRule;
        private readonly WatcherConfiguration _watcherConfiguration;

        public WatcherPilot(WatcherBrainBody body, IWatcherPathRule watcherPathRule, WatcherConfiguration watcherConfiguration) {
            _body = body;
            _watcherPathRule = watcherPathRule;
            _watcherConfiguration = watcherConfiguration;
        }

        // True once the goal is in sight and within the reach.
        public bool FlyTo(Vector3 goal, in WatcherHullObstacle hull, float maxSpeed, float reach) {
            Vector3 position = _body.Motor.LocalPosition;
            WatcherWaypoint waypoint = _watcherPathRule.NextWaypoint(position, goal, hull, _watcherConfiguration.HullMargin,
                _watcherConfiguration.OverTopClearance);
            _body.Motor.Steer(waypoint.Point, waypoint.IsGoal, maxSpeed);
            return waypoint.IsGoal && (goal - position).sqrMagnitude <= reach * reach;
        }
    }
}
