using Features.BehaviourTreeModule;
using Features.GrabModule.Scripts;
using Features.WatcherModule.Configuration;
using Features.WatcherModule.Core;
using Features.WatcherModule.Server;
using UnityEngine;

namespace Features.WatcherModule.Brain {
    // Goes for the parcel lying on the deck (the tree lets only one watcher at a time in, by its claim): over the hull's
    // side and the deck's clearance to hover right above it, gnaws at it for a moment (the crew's chance to slap it off),
    // then takes it in its claws. Fails when the parcel is gone.
    public sealed class WatcherStealNode : BtNode {
        private readonly WatcherBrainBody _body;
        private readonly WatcherPilot _pilot;
        private readonly IWatcherShipSenses _watcherShipSenses;
        private readonly WatcherClaimsModel _watcherClaimsModel;
        private readonly WatcherConfiguration _watcherConfiguration;
        private double _takeAt;
        private bool _isOverParcel;

        public WatcherStealNode(string name, WatcherBrainBody body, WatcherPilot pilot, IWatcherShipSenses watcherShipSenses,
                                WatcherClaimsModel watcherClaimsModel, WatcherConfiguration watcherConfiguration) : base(name) {
            _body = body;
            _pilot = pilot;
            _watcherShipSenses = watcherShipSenses;
            _watcherClaimsModel = watcherClaimsModel;
            _watcherConfiguration = watcherConfiguration;
        }

        protected override void OnStart() {
            _watcherClaimsModel.ClaimParcel(_body.Id);
            _isOverParcel = false;
            _body.StateSync.ServerSetActivity(WatcherActivity.Fly);
        }

        protected override BtStatus OnRun(float deltaTime) {
            if (_watcherShipSenses.TryGetParcel(out Grabbable parcel, out Vector3 parcelPosition, out _) == false
                || _watcherShipSenses.TryGetObstacle(out WatcherHullObstacle hull) == false)
                return BtStatus.Failure;

            Vector3 hover = parcelPosition + Vector3.up * _watcherConfiguration.ParcelHover;
            if (_pilot.FlyTo(hover, hull, _watcherConfiguration.FlySpeed, _watcherConfiguration.GrabDistance) == false)
                return BtStatus.Running;

            if (_isOverParcel == false) {
                _isOverParcel = true;
                _takeAt = Clock.ElapsedSeconds + _watcherConfiguration.GrabHoldSeconds;
                _body.StateSync.ServerSetActivity(WatcherActivity.Gnaw);
            }

            if (Clock.ElapsedSeconds < _takeAt)
                return BtStatus.Running;

            _body.StateSync.ServerSetActivity(WatcherActivity.Fly);
            _body.ParcelCarrier.ServerTake(parcel);
            return BtStatus.Success;
        }

        protected override void OnStop() =>
            _watcherClaimsModel.ReleaseParcel(_body.Id);
    }
}
