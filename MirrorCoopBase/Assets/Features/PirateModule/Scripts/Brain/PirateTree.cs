using Features.BehaviourTreeModule;
using Features.PirateModule.Configuration;
using Features.PirateModule.Core;

namespace Features.PirateModule.Brain {
    // A lobby pirate's brain, on the server. By priority: dead → nothing (PirateDeath lays it down and removes it);
    // knocked down → lie until the ragdoll gets up; blown off the
    // island → drift back to it; a player close by → stop and look at them; otherwise walk to another walk point and rest
    // there a moment.
    public sealed class PirateTree : BtTree {
        private readonly PirateBrainBody _body;
        private readonly IPirateWalkRule _walkRule;
        private readonly IPirateReturnRule _returnRule;
        private readonly PirateSenses _senses;
        private readonly PirateConfiguration _configuration;
        private readonly System.Random _random = new();

        public PirateTree(PirateBrainBody body, IPirateWalkRule walkRule, IPirateReturnRule returnRule, PirateSenses senses,
            PirateConfiguration configuration) {
            _returnRule = returnRule;
            _body = body;
            _walkRule = walkRule;
            _senses = senses;
            _configuration = configuration;
        }

        public override float TicksPerSecond => _configuration.ThinksPerSecond;

        protected override BtNode Describe(BtBuilder builder) =>
            builder
                .Priority("Pirate")
                    .Guard("Dead", IsDead).Do("Lie dead", LieStill)
                    .Guard("Knocked down", IsKnockedDown).Do("Lie until up", LieStill)
                    .Guard("Blown off the island", IsDrifting).Add(new PirateReturnNode("Drift back", _body, _walkRule, _returnRule, _configuration))
                    .Guard("Player close", IsPlayerClose).Add(new PirateWatchNode("Look at the player", _body, _senses, _configuration))
                    .Sequence("Wander")
                        .Add(new PirateWalkNode("Walk to a point", _body, _walkRule, _configuration, _random))
                        .Add(new PirateRestNode("Rest", _body, _walkRule, _configuration, _random))
                    .End()
                .End()
                .Build();

        private bool IsDead() =>
            _body.Health.IsAlive == false;

        private bool IsKnockedDown() =>
            _body.Driver.IsKnockedDown;

        // The ragdoll lies limp and gets up by itself (RagdollKnockdown); the brain only stops steering meanwhile.
        private BtStatus LieStill(float deltaTime) {
            _body.Controls.Stop();
            return BtStatus.Running;
        }

        private bool IsDrifting() =>
            _body.Drift.IsDrifting;

        private bool IsPlayerClose() =>
            _senses.TryFindNearestPlayer(_body.Position, _configuration.WatchDistance, out _);
    }
}
