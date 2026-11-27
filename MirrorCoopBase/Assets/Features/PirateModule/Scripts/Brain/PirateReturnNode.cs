using Features.BehaviourTreeModule;
using Features.PirateModule.Configuration;
using Features.PirateModule.Core;
using UnityEngine;

namespace Features.PirateModule.Brain {
    // While the pirate drifts in open space (blown off its island): pushes it toward a spot above its nearest walk
    // point, so it comes back; the drift ends over the island's floor and it lands. Running as long as it is ticked.
    public sealed class PirateReturnNode : BtNode {
        private readonly PirateBrainBody _body;
        private readonly IPirateWalkRule _walkRule;
        private readonly PirateConfiguration _configuration;

        public PirateReturnNode(string name, PirateBrainBody body, IPirateWalkRule walkRule, PirateConfiguration configuration)
            : base(name) {
            _body = body;
            _walkRule = walkRule;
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
            Vector3 direction = target - position;
            _body.Controls.SetDriftPush(direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.zero);
            _body.Driver.LookAlong(direction);
            return BtStatus.Running;
        }

        protected override void OnStop() {
            _body.Controls.SetDriftPush(Vector3.zero);
            // Where it lands is not a walk point: the next walk picks any.
            _body.CurrentPoint = -1;
        }
    }
}
