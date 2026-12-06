using System.Collections.Generic;
using Features.BehaviourTreeModule;
using Features.ShipModule.Scripts;
using Features.WatcherModule.Configuration;
using Features.WatcherModule.Core;
using Features.WatcherModule.Server;
using UnityEngine;

namespace Features.WatcherModule.Brain {
    // Picks the nearest rim spot no other watcher gnaws, flies there around the hull, then hangs there facing the hull
    // and bites it every few seconds (the hull's HP through the ship's damage path, an attack clip on every peer).
    // Knocked off the spot it flies back. Runs until something above it in the tree takes over.
    public sealed class WatcherGnawNode : BtNode {
        // Pushed this far off its spot (a share of the arrive distance) it flies back instead of biting.
        private const float LOST_SPOT_SHARE = 6f;
        // The first bite comes after this share of the bite interval.
        private const float FIRST_BITE_SHARE = 0.5f;

        private readonly WatcherBrainBody _body;
        private readonly WatcherPilot _pilot;
        private readonly IWatcherShipSenses _watcherShipSenses;
        private readonly IWatcherHullRule _watcherHullRule;
        private readonly IWatcherTargetRule _watcherTargetRule;
        private readonly IWatcherBiteService _watcherBiteService;
        private readonly WatcherClaimsModel _watcherClaimsModel;
        private readonly WatcherConfiguration _watcherConfiguration;
        private readonly List<WatcherGnawSpot> _spots = new();
        private readonly List<bool> _takenByOthers = new();
        private int _spot = -1;
        private bool _isGnawing;
        private double _nextBiteAt;

        public override string DebugText => _isGnawing ? $"gnawing spot {_spot}" : $"flying to spot {_spot}";

        public WatcherGnawNode(string name, WatcherBrainBody body, WatcherPilot pilot, IWatcherShipSenses watcherShipSenses,
                               IWatcherHullRule watcherHullRule, IWatcherTargetRule watcherTargetRule, IWatcherBiteService watcherBiteService,
                               WatcherClaimsModel watcherClaimsModel, WatcherConfiguration watcherConfiguration) : base(name) {
            _body = body;
            _pilot = pilot;
            _watcherShipSenses = watcherShipSenses;
            _watcherHullRule = watcherHullRule;
            _watcherTargetRule = watcherTargetRule;
            _watcherBiteService = watcherBiteService;
            _watcherClaimsModel = watcherClaimsModel;
            _watcherConfiguration = watcherConfiguration;
        }

        protected override void OnStart() {
            _spot = -1;
            _isGnawing = false;
            _body.StateSync.ServerSetActivity(WatcherActivity.Fly);
        }

        protected override BtStatus OnRun(float deltaTime) {
            if (_watcherShipSenses.TryGetObstacle(out WatcherHullObstacle hull) == false)
                return BtStatus.Failure;

            _watcherHullRule.FillGnawSpots(hull, _watcherConfiguration.GnawStandOff, _watcherConfiguration.GnawHeightAboveDeck, _spots);
            if (_spot < 0 && TryPickSpot() == false)
                return BtStatus.Failure;

            WatcherGnawSpot spot = _spots[_spot];
            if (_isGnawing)
                Gnaw(spot, hull);
            else
                Approach(spot, hull);

            return BtStatus.Running;
        }

        protected override void OnStop() {
            _watcherClaimsModel.ReleaseSpot(_body.Id);
            _spot = -1;
            _isGnawing = false;
        }

        private bool TryPickSpot() {
            _watcherClaimsModel.FillTakenByOthers(_body.Id, _spots.Count, _takenByOthers);
            _spot = _watcherTargetRule.PickGnawSpot(_body.Motor.LocalPosition, _spots, _takenByOthers);
            if (_spot < 0)
                return false;

            _watcherClaimsModel.ClaimSpot(_body.Id, _spot);
            return true;
        }

        private void Approach(WatcherGnawSpot spot, in WatcherHullObstacle hull) {
            if (_pilot.FlyTo(spot.Position, hull, _watcherConfiguration.FlySpeed, _watcherConfiguration.ArriveDistance) == false)
                return;

            _isGnawing = true;
            _nextBiteAt = Clock.ElapsedSeconds + _watcherConfiguration.BiteSeconds * FIRST_BITE_SHARE;
            _body.StateSync.ServerSetActivity(WatcherActivity.Gnaw);
        }

        private void Gnaw(WatcherGnawSpot spot, in WatcherHullObstacle hull) {
            _body.Motor.Hold(spot.Position, spot.Facing);
            float lostDistance = _watcherConfiguration.ArriveDistance * LOST_SPOT_SHARE;
            if ((spot.Position - _body.Motor.LocalPosition).sqrMagnitude > lostDistance * lostDistance) {
                _isGnawing = false;
                _body.StateSync.ServerSetActivity(WatcherActivity.Fly);
                return;
            }

            if (Clock.ElapsedSeconds < _nextBiteAt)
                return;

            _nextBiteAt += _watcherConfiguration.BiteSeconds;
            Bite(spot, hull);
        }

        // The bite lands on the hull's rim: in from the spot by the stand-off, at the deck's surface.
        private void Bite(WatcherGnawSpot spot, in WatcherHullObstacle hull) {
            if (_watcherShipSenses.TryGetShip(out ShipBase ship) == false)
                return;

            Vector3 rim = spot.Position + spot.Facing * _watcherConfiguration.GnawStandOff;
            rim.y = hull.Top;
            Vector3 hullPoint = ship.transform.TransformPoint(rim);
            _body.StateSync.ServerBite();
            _watcherBiteService.ServerBite(hullPoint, _body.Id);
        }
    }
}
