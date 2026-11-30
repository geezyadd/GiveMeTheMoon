using System.Collections.Generic;
using Features.BehaviourTreeModule;
using Features.PirateModule.Configuration;
using Features.PirateModule.Core;
using UnityEngine;

namespace Features.PirateModule.Brain {
    // A pirate's brain, on the server. By priority: dead → nothing (PirateDeath lays it down and removes it);
    // knocked down → lie until the ragdoll gets up; drifting in open space → fly to its target island and land; else the
    // patrol: stay on its island a while (walk to spots, rest, look at and shoot at a near player while resting), pick another island
    // no other pirate takes, walk off the edge toward it (the drift starts, the flight branch takes over). On an attacking
    // island it goes for a near player instead (PirateHunt): the next island is theirs, taken or not.
    public sealed class PirateTree : BtTree {
        private readonly PirateBrainBody _body;
        private readonly IPirateWalkRule _walkRule;
        private readonly IPirateReturnRule _returnRule;
        private readonly IPiratePatrolRule _patrolRule;
        private readonly PirateIslandClaims _claims;
        private readonly PirateSenses _senses;
        private readonly PirateConfiguration _configuration;
        private readonly PirateGunner _gunner;
        private readonly PirateHunt _hunt;
        private readonly System.Random _random = new();
        private readonly List<bool> _takenByOthers = new();

        public PirateTree(PirateBrainBody body, IPirateWalkRule walkRule, IPirateReturnRule returnRule,
            IPiratePatrolRule patrolRule, IPirateShootRule shootRule, PirateIslandClaims claims, PirateSenses senses,
            PirateConfiguration configuration) {
            _body = body;
            _walkRule = walkRule;
            _returnRule = returnRule;
            _patrolRule = patrolRule;
            _claims = claims;
            _senses = senses;
            _configuration = configuration;
            _gunner = new PirateGunner(body, shootRule, senses, configuration, _random);
            _hunt = new PirateHunt(body, senses, _gunner);
            _body.Controls.SetDriftPushScale(_configuration.FlightSpeedScale);
            _claims.SetCurrent(_body, _body.CurrentIsland);
        }

        public override float TicksPerSecond => _configuration.ThinksPerSecond;

        protected override BtNode Describe(BtBuilder builder) =>
            builder
                .Priority("Pirate")
                    .Guard("Dead", IsDead).Do("Lie dead", LieStill)
                    .Guard("Knocked down", IsKnockedDown).Do("Lie until up", LieStill)
                    .Guard("In open space", IsDrifting).Add(new PirateFlyNode("Fly to the island", _body, _returnRule, _claims, _hunt, _configuration, _random))
                    .Sequence("Patrol")
                        .Add(new PirateStayNode("Stay on the island", _body, _walkRule, _senses, _gunner, _hunt, _configuration, _random))
                        .Do("Pick the next island", PickNextIsland)
                        .Add(new PirateLeaveNode("Step off toward it", _body, _claims, _hunt, _configuration))
                    .End()
                .End()
                .Build();

        private bool IsDead() =>
            _body.Health.IsAlive == false;

        private bool IsKnockedDown() =>
            _body.Driver.IsKnockedDown;

        private bool IsDrifting() =>
            _body.Drift.IsDrifting;

        // The ragdoll lies limp and gets up by itself (RagdollKnockdown); the brain only stops steering meanwhile.
        private BtStatus LieStill(float deltaTime) {
            _body.Controls.Stop();
            return BtStatus.Running;
        }

        private BtStatus PickNextIsland(float deltaTime) {
            int next = FindNextIsland();
            if (next < 0 || next == _body.CurrentIsland)
                return BtStatus.Failure;

            _body.TargetIsland = next;
            _claims.SetTarget(_body, next);
            return BtStatus.Success;
        }

        private int FindNextIsland() {
            if (_hunt.TryFindPrey(out Vector3 prey))
                return _hunt.IslandOf(prey);

            _claims.FillTakenByOthers(_body, _body.Islands.Count, _takenByOthers);
            return _patrolRule.PickNextIsland(_body.CurrentIsland, _takenByOthers, _random);
        }
    }
}
