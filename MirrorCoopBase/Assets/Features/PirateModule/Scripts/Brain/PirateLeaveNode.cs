using Features.BehaviourTreeModule;
using Features.PirateModule.Configuration;
using Features.PirateModule.Island;
using UnityEngine;

namespace Features.PirateModule.Brain {
    // Walks toward the next island of the patrol until it steps off the edge of this one: in open space its drift
    // begins and the flight branch takes over. Failure when it has not left in time (a wall in the way) or has no
    // target; the target is dropped then, so the patrol picks again after the next stay. Failure too as soon as it has
    // a player it goes for in range and in sight (PirateHunt): it stays and fights.
    public sealed class PirateLeaveNode : BtNode {
        private readonly PirateBrainBody _body;
        private readonly PirateIslandClaims _claims;
        private readonly PirateHunt _hunt;
        private readonly PirateConfiguration _configuration;

        private double _giveUpAt;

        public PirateLeaveNode(string name, PirateBrainBody body, PirateIslandClaims claims, PirateHunt hunt, PirateConfiguration configuration)
            : base(name) {
            _body = body;
            _claims = claims;
            _hunt = hunt;
            _configuration = configuration;
        }

        public override string DebugText =>
            _body.TryGetIsland(_body.TargetIsland, out PiratePatrolIsland island) ? "to " + island.Name : string.Empty;

        protected override void OnStart() =>
            _giveUpAt = Clock.ElapsedSeconds + _configuration.WalkGiveUpSeconds;

        protected override BtStatus OnRun(float deltaTime) {
            if (_body.TryGetIsland(_body.TargetIsland, out PiratePatrolIsland target) == false || Clock.ElapsedSeconds >= _giveUpAt
                || _hunt.Shoot(Clock.ElapsedSeconds)) {
                DropTarget();
                return BtStatus.Failure;
            }

            Vector3 direction = target.Bounds.center - _body.Position;
            direction.y = 0f;
            direction.Normalize();
            _body.Controls.SetWish(direction * _configuration.WalkSpeedShare);
            _body.Driver.LookAlong(direction);
            return BtStatus.Running;
        }

        protected override void OnStop() =>
            _body.Controls.SetWish(Vector3.zero);

        private void DropTarget() {
            _body.TargetIsland = -1;
            _claims.SetTarget(_body, -1);
        }
    }
}
