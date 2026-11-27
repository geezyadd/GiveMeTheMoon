using System.Globalization;
using Features.BehaviourTreeModule;
using Features.PirateModule.Configuration;
using Features.PirateModule.Core;
using UnityEngine;

namespace Features.PirateModule.Brain {
    // Stands still for a random time between the configured shortest and longest rest, then Success.
    public sealed class PirateRestNode : BtNode {
        private const string LEFT_FORMAT = "{0:0.0} s left";

        private readonly PirateBrainBody _body;
        private readonly IPirateWalkRule _walkRule;
        private readonly PirateConfiguration _configuration;
        private readonly System.Random _random;

        private double _restUntil;

        public PirateRestNode(string name, PirateBrainBody body, IPirateWalkRule walkRule, PirateConfiguration configuration,
            System.Random random) : base(name) {
            _body = body;
            _walkRule = walkRule;
            _configuration = configuration;
            _random = random;
        }

        public override string DebugText =>
            Status == BtStatus.Running
                ? string.Format(CultureInfo.InvariantCulture, LEFT_FORMAT, _restUntil - Clock.ElapsedSeconds)
                : string.Empty;

        protected override void OnStart() {
            _restUntil = Clock.ElapsedSeconds
                + _walkRule.PickRestSeconds(_configuration.RestMinSeconds, _configuration.RestMaxSeconds, _random);
            _body.Controls.SetWish(Vector3.zero);
        }

        protected override BtStatus OnRun(float deltaTime) =>
            Clock.ElapsedSeconds >= _restUntil ? BtStatus.Success : BtStatus.Running;
    }
}
