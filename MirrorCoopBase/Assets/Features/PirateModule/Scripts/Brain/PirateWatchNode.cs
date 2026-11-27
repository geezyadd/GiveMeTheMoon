using Features.BehaviourTreeModule;
using Features.PirateModule.Configuration;
using UnityEngine;

namespace Features.PirateModule.Brain {
    // A player came close: the pirate stops and turns to the nearest one, and keeps looking while it is ticked (the
    // guard above it ends the branch once nobody is that close). It only watches; attacking is a later step.
    public sealed class PirateWatchNode : BtNode {
        private readonly PirateBrainBody _body;
        private readonly PirateSenses _senses;
        private readonly PirateConfiguration _configuration;

        public PirateWatchNode(string name, PirateBrainBody body, PirateSenses senses, PirateConfiguration configuration)
            : base(name) {
            _body = body;
            _senses = senses;
            _configuration = configuration;
        }

        protected override void OnStart() =>
            _body.Controls.SetWish(Vector3.zero);

        protected override BtStatus OnRun(float deltaTime) {
            Vector3 position = _body.Position;
            if (_senses.TryFindNearestPlayer(position, _configuration.WatchDistance, out Vector3 player))
                _body.Driver.LookAlong(player - position);

            return BtStatus.Running;
        }
    }
}
