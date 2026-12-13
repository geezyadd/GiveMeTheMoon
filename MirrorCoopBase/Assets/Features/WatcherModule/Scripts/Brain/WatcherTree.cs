using Features.BehaviourTreeModule;
using Features.GrabModule.Scripts;
using Features.WatcherModule.Configuration;
using Features.WatcherModule.Core;
using Features.WatcherModule.Server;
using UnityEngine;

namespace Features.WatcherModule.Brain {
    // A watcher's brain, on the server. By priority: dead → sink and go; stunned by a slap → tumble until it wears
    // off; carrying the parcel → fly off with it and let it go far out; called off, tired or no cruising ship → fly
    // away; the parcel lies free on the deck and no other watcher goes for it → steal it; else gnaw the nearest free
    // rim spot of the hull.
    public sealed class WatcherTree : BtTree {
        private readonly WatcherBrainBody _body;
        private readonly IWatcherShipSenses _watcherShipSenses;
        private readonly IWatcherHullRule _watcherHullRule;
        private readonly IWatcherTargetRule _watcherTargetRule;
        private readonly IWatcherBiteService _watcherBiteService;
        private readonly WatcherClaimsModel _watcherClaimsModel;
        private readonly WatcherSwarmModel _watcherSwarmModel;
        private readonly WatcherConfiguration _watcherConfiguration;
        private readonly WatcherPilot _pilot;

        public override float TicksPerSecond => _watcherConfiguration.ThinksPerSecond;

        public WatcherTree(WatcherBrainBody body, IWatcherShipSenses watcherShipSenses, IWatcherPathRule watcherPathRule,
                           IWatcherHullRule watcherHullRule, IWatcherTargetRule watcherTargetRule, IWatcherBiteService watcherBiteService,
                           WatcherClaimsModel watcherClaimsModel, WatcherSwarmModel watcherSwarmModel, WatcherConfiguration watcherConfiguration) {
            _body = body;
            _watcherShipSenses = watcherShipSenses;
            _watcherHullRule = watcherHullRule;
            _watcherTargetRule = watcherTargetRule;
            _watcherBiteService = watcherBiteService;
            _watcherClaimsModel = watcherClaimsModel;
            _watcherSwarmModel = watcherSwarmModel;
            _watcherConfiguration = watcherConfiguration;
            _pilot = new WatcherPilot(body, watcherPathRule, watcherConfiguration);
        }

        protected override BtNode Describe(BtBuilder builder) =>
            builder
                .Priority("Watcher")
                    .Guard("Dead", IsDead).Add(new WatcherDeathNode("Sink and go", _body, _watcherConfiguration))
                    .Guard("Stunned", IsStunned).Do("Tumble", Tumble)
                    .Guard("Carrying the parcel", IsCarrying)
                        .Add(new WatcherFlyOffNode("Fly off with it", _body, _pilot, _watcherShipSenses, _watcherHullRule, _watcherConfiguration))
                    .Guard("Leaving", IsLeaving)
                        .Add(new WatcherFlyOffNode("Fly away", _body, _pilot, _watcherShipSenses, _watcherHullRule, _watcherConfiguration))
                    .Guard("Parcel free on the deck", CanSteal)
                        .Add(new WatcherStealNode("Steal the parcel", _body, _pilot, _watcherShipSenses, _watcherClaimsModel, _watcherConfiguration))
                    .Add(new WatcherGnawNode("Gnaw the rim", _body, _pilot, _watcherShipSenses, _watcherHullRule, _watcherTargetRule,
                        _watcherBiteService, _watcherClaimsModel, _watcherConfiguration))
                .End()
                .Build();

        private bool IsDead() =>
            _body.Health.IsAlive == false;

        private bool IsStunned() =>
            _body.SlapReaction.IsStunned;

        private bool IsCarrying() =>
            _body.ParcelCarrier.IsCarrying;

        private bool IsLeaving() =>
            _watcherSwarmModel.IsRecalled
            || Clock.ElapsedSeconds >= _watcherConfiguration.GiveUpSeconds
            || _watcherShipSenses.IsCruising == false;

        // The motor carries the slap's throw out; the brain only shows the stun meanwhile.
        private BtStatus Tumble(float deltaTime) {
            _body.StateSync.ServerSetActivity(WatcherActivity.Stunned);
            return BtStatus.Running;
        }

        private bool CanSteal() {
            if (_watcherShipSenses.TryGetParcel(out Grabbable parcel, out Vector3 parcelPosition, out bool isOnBoard) == false
                || _watcherShipSenses.TryGetObstacle(out WatcherHullObstacle hull) == false)
                return false;

            WatcherStealSituation situation = new(isOnBoard, parcel.CanBeGrabbed,
                _watcherHullRule.IsOnDeck(parcelPosition, hull, _watcherConfiguration.ParcelMaxHeightAboveDeck),
                _watcherClaimsModel.IsParcelClaimedByOther(_body.Id), (float)Clock.ElapsedSeconds, _watcherConfiguration.StealDelaySeconds);
            return _watcherTargetRule.CanSteal(situation);
        }
    }
}
