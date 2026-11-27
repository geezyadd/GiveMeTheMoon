using Features.BehaviourTreeModule;
using Features.PirateModule.Configuration;
using Features.PirateModule.Core;

namespace Features.PirateModule.Brain {
    // A lobby pirate's brain, on the server. By priority: blown off the island → drift back to it; otherwise walk to
    // another walk point and rest there a moment. Looking at players, knockdown, HP and death are later steps.
    public sealed class PirateTree : BtTree {
        private readonly PirateBrainBody _body;
        private readonly IPirateWalkRule _walkRule;
        private readonly PirateConfiguration _configuration;
        private readonly System.Random _random = new();

        public PirateTree(PirateBrainBody body, IPirateWalkRule walkRule, PirateConfiguration configuration) {
            _body = body;
            _walkRule = walkRule;
            _configuration = configuration;
        }

        public override float TicksPerSecond => _configuration.ThinksPerSecond;

        protected override BtNode Describe(BtBuilder builder) =>
            builder
                .Priority("Pirate")
                    .Guard("Blown off the island", IsDrifting).Add(new PirateReturnNode("Drift back", _body, _walkRule, _configuration))
                    .Sequence("Wander")
                        .Add(new PirateWalkNode("Walk to a point", _body, _walkRule, _configuration, _random))
                        .Add(new PirateRestNode("Rest", _body, _walkRule, _configuration, _random))
                    .End()
                .End()
                .Build();

        private bool IsDrifting() =>
            _body.Drift.IsDrifting;
    }
}
