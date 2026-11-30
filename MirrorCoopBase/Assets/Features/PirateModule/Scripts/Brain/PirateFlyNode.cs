using Features.BehaviourTreeModule;
using Features.PirateModule.Configuration;
using Features.PirateModule.Core;
using Features.PirateModule.Island;
using UnityEngine;

namespace Features.PirateModule.Brain {
    // While the pirate drifts in open space (it stepped off for the next island, or was blown off): flies to its target
    // island (the one it stands on when it has none, the nearest when neither) around the rocks (PirateReturnRule: out
    // from under an island, up beside it, then over to a spot above a random place on its top). The drift ends only
    // over that island (PirateDrift's landing), and the pirate lands; then that island is the one it stands on.
    // On the way it shoots at a player it goes for (PirateHunt).
    public sealed class PirateFlyNode : BtNode {
        // A pirate counts as standing on an island this far past its bounds, meters.
        private const float LANDED_MARGIN = 1f;

        private readonly PirateBrainBody _body;
        private readonly IPirateReturnRule _returnRule;
        private readonly PirateIslandClaims _claims;
        private readonly PirateHunt _hunt;
        private readonly PirateConfiguration _configuration;
        private readonly System.Random _random;

        private int _island = -1;
        private Vector3 _spot;

        public PirateFlyNode(string name, PirateBrainBody body, IPirateReturnRule returnRule, PirateIslandClaims claims,
            PirateHunt hunt, PirateConfiguration configuration, System.Random random) : base(name) {
            _body = body;
            _returnRule = returnRule;
            _claims = claims;
            _hunt = hunt;
            _configuration = configuration;
            _random = random;
        }

        public override bool CanEnter => _body.Islands.Count > 0;

        public override string DebugText =>
            _body.TryGetIsland(_island, out PiratePatrolIsland island) ? "to " + island.Name : string.Empty;

        protected override void OnStart() {
            _body.Controls.SetWish(Vector3.zero);
            _island = _body.TargetIsland >= 0 ? _body.TargetIsland
                : _body.CurrentIsland >= 0 ? _body.CurrentIsland
                : _body.FindNearestIsland();
            if (_body.TryGetIsland(_island, out PiratePatrolIsland island) == false)
                return;

            if (island.TryPickSpot(_random, out _spot) == false)
                _spot = new Vector3(island.Bounds.center.x, island.Bounds.max.y, island.Bounds.center.z);
            _body.TargetIsland = _island;
            _claims.SetTarget(_body, _island);
            _body.Drift.ServerSetLanding(island.Bounds);
        }

        protected override BtStatus OnRun(float deltaTime) {
            if (_body.TryGetIsland(_island, out PiratePatrolIsland island) == false)
                return BtStatus.Failure;

            Vector3 target = _spot + Vector3.up * _configuration.ReturnHeight;
            Vector3 position = _body.Position;
            Vector3 push = _returnRule.Steer(island.Bounds, position, target, island.HasRockAbove(position),
                island.HasRockBelow(position), _configuration.ReturnClearance);
            _body.Controls.SetDriftPush(push);
            if (_hunt.Shoot(Clock.ElapsedSeconds) == false)
                _body.Driver.LookAlong(push);
            return BtStatus.Running;
        }

        protected override void OnStop() {
            _body.Controls.SetDriftPush(Vector3.zero);
            // Interrupted in the air (knocked down, dead): the flight goes on later with the same target.
            if (_body.Drift.IsDrifting)
                return;

            _body.Drift.ServerClearLanding();
            _body.CurrentIsland = _body.FindIslandUnder(LANDED_MARGIN);
            _body.TargetIsland = -1;
            _claims.SetCurrent(_body, _body.CurrentIsland);
            _claims.SetTarget(_body, -1);
        }
    }
}
