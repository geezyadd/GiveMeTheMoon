using Features.BehaviourTreeModule;
using Features.PirateModule.Configuration;
using Features.PirateModule.Core;
using UnityEngine;

namespace Features.PirateModule.Brain {
    // While the pirate drifts in open space (blown off its island): pushes it back around the island's rocks to a spot
    // above its nearest walk point (PirateReturnRule: out from under the island, up beside it, then over to the spot);
    // the drift ends over the island's floor and it lands. Running as long as it is ticked.
    public sealed class PirateReturnNode : BtNode {
        private readonly PirateBrainBody _body;
        private readonly IPirateWalkRule _walkRule;
        private readonly IPirateReturnRule _returnRule;
        private readonly PirateConfiguration _configuration;

        public PirateReturnNode(string name, PirateBrainBody body, IPirateWalkRule walkRule, IPirateReturnRule returnRule,
            PirateConfiguration configuration) : base(name) {
            _body = body;
            _walkRule = walkRule;
            _returnRule = returnRule;
            _configuration = configuration;
        }

        public override bool CanEnter => _body.WalkPoints.Count > 0;

        protected override void OnStart() =>
            _body.Controls.SetWish(Vector3.zero);

        protected override BtStatus OnRun(float deltaTime) {
            Vector3 position = _body.Position;
            int nearest = _walkRule.FindNearest(_body.WalkPoints, position);
            if (nearest < 0)
                return BtStatus.Failure;

            Vector3 target = _body.WalkPoints[nearest] + Vector3.up * _configuration.ReturnHeight;
            Vector3 push = _returnRule.Steer(_body.IslandBounds, position, target, _configuration.ReturnClearance,
                _configuration.ReturnEdgeMargin);
            _body.Controls.SetDriftPush(push);
            _body.Driver.LookAlong(push);
            return BtStatus.Running;
        }

        protected override void OnStop() {
            _body.Controls.SetDriftPush(Vector3.zero);
            // Where it lands is not a walk point: the next walk picks any.
            _body.CurrentPoint = -1;
        }
    }
}
