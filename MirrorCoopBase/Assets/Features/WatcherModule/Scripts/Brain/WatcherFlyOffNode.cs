using Features.BehaviourTreeModule;
using Features.WatcherModule.Configuration;
using Features.WatcherModule.Core;
using Features.WatcherModule.Server;
using UnityEngine;

namespace Features.WatcherModule.Brain {
    // Flies away from the ship (out from its middle, up past the deck) and is gone once far enough; a thief lets the
    // parcel go there, so it drifts far behind the ship and is lost. Used by a thief, a called-off or tired watcher.
    public sealed class WatcherFlyOffNode : BtNode {
        // It aims this much past the escape distance, so it is still at speed when it crosses it.
        private const float AIM_PAST_SHARE = 1.25f;

        private readonly WatcherBrainBody _body;
        private readonly WatcherPilot _pilot;
        private readonly IWatcherShipSenses _watcherShipSenses;
        private readonly IWatcherHullRule _watcherHullRule;
        private readonly WatcherConfiguration _watcherConfiguration;
        private Vector3 _escapePoint;
        private bool _hasEscapePoint;

        public WatcherFlyOffNode(string name, WatcherBrainBody body, WatcherPilot pilot, IWatcherShipSenses watcherShipSenses,
                                 IWatcherHullRule watcherHullRule, WatcherConfiguration watcherConfiguration) : base(name) {
            _body = body;
            _pilot = pilot;
            _watcherShipSenses = watcherShipSenses;
            _watcherHullRule = watcherHullRule;
            _watcherConfiguration = watcherConfiguration;
        }

        protected override void OnStart() {
            _hasEscapePoint = false;
            _body.StateSync.ServerSetActivity(WatcherActivity.Fly);
        }

        protected override BtStatus OnRun(float deltaTime) {
            if (_watcherShipSenses.TryGetObstacle(out WatcherHullObstacle hull) == false) {
                Vanish();
                return BtStatus.Running;
            }

            if (_hasEscapePoint == false) {
                _escapePoint = _watcherHullRule.EscapePoint(_body.Motor.LocalPosition, hull, _watcherConfiguration.EscapeDistance * AIM_PAST_SHARE,
                    _watcherConfiguration.EscapeClimb);
                _hasEscapePoint = true;
            }

            float speed = _body.ParcelCarrier.IsCarrying ? _watcherConfiguration.CarrySpeed : _watcherConfiguration.FlySpeed;
            _pilot.FlyTo(_escapePoint, hull, speed, 0f);
            Vector3 fromMiddle = _body.Motor.LocalPosition - hull.Center;
            fromMiddle.y = 0f;
            if (fromMiddle.sqrMagnitude >= _watcherConfiguration.EscapeDistance * _watcherConfiguration.EscapeDistance)
                Vanish();

            return BtStatus.Running;
        }

        private void Vanish() {
            _body.ParcelCarrier.ServerDrop();
            _body.RequestRemoval();
        }
    }
}
