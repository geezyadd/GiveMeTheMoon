using System.Globalization;
using Features.BehaviourTreeModule;
using Features.PirateModule.Configuration;
using Features.PirateModule.Core;
using UnityEngine;

namespace Features.PirateModule.Brain {
    // Walks to another walk point of the island at the walking pace: Success there, Failure when it has not got there
    // in time (something is in the way).
    public sealed class PirateWalkNode : BtNode {
        private const string TARGET_FORMAT = "to point {0}";

        private readonly PirateBrainBody _body;
        private readonly IPirateWalkRule _walkRule;
        private readonly PirateConfiguration _configuration;
        private readonly System.Random _random;

        private int _target = -1;
        private double _giveUpAt;

        public PirateWalkNode(string name, PirateBrainBody body, IPirateWalkRule walkRule, PirateConfiguration configuration,
            System.Random random) : base(name) {
            _body = body;
            _walkRule = walkRule;
            _configuration = configuration;
            _random = random;
        }

        public override bool CanEnter => _body.WalkPoints.Count > 0;

        public override string DebugText =>
            _target < 0 ? string.Empty : string.Format(CultureInfo.InvariantCulture, TARGET_FORMAT, _target);

        protected override void OnStart() {
            _target = _walkRule.PickNext(_body.CurrentPoint, _body.WalkPoints.Count, _random);
            _giveUpAt = Clock.ElapsedSeconds + _configuration.WalkGiveUpSeconds;
        }

        protected override BtStatus OnRun(float deltaTime) {
            if (_target < 0)
                return BtStatus.Failure;

            Vector3 target = _body.WalkPoints[_target];
            Vector3 position = _body.Position;
            if (_walkRule.HasArrived(position, target, _configuration.ArriveDistance)) {
                _body.CurrentPoint = _target;
                return BtStatus.Success;
            }

            if (Clock.ElapsedSeconds >= _giveUpAt)
                return BtStatus.Failure;

            Vector3 direction = target - position;
            direction.y = 0f;
            direction.Normalize();
            _body.Controls.SetWish(direction * _configuration.WalkSpeedShare);
            _body.Driver.LookAlong(direction);
            return BtStatus.Running;
        }

        protected override void OnStop() =>
            _body.Controls.SetWish(Vector3.zero);
    }
}
