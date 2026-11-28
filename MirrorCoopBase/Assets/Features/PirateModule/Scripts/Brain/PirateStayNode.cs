using System.Globalization;
using Features.BehaviourTreeModule;
using Features.PirateModule.Configuration;
using Features.PirateModule.Core;
using Features.PirateModule.Island;
using UnityEngine;

namespace Features.PirateModule.Brain {
    // A pirate's time on the island it stands on: for a random stay time it walks to random spots on the island and
    // rests at each a moment, turning to the nearest player within its watch distance while it rests. Success when the
    // stay is over (at the end of a rest); also at once when it stands on no patrol island.
    public sealed class PirateStayNode : BtNode {
        private const string WALK_TEXT = "walk, stay {0:0} s left";
        private const string REST_TEXT = "rest, stay {0:0} s left";

        private readonly PirateBrainBody _body;
        private readonly IPirateWalkRule _walkRule;
        private readonly PirateSenses _senses;
        private readonly PirateConfiguration _configuration;
        private readonly System.Random _random;

        private double _stayUntil;
        private bool _isResting;
        private Vector3 _spot;
        private double _phaseUntil;

        public PirateStayNode(string name, PirateBrainBody body, IPirateWalkRule walkRule, PirateSenses senses,
            PirateConfiguration configuration, System.Random random) : base(name) {
            _body = body;
            _walkRule = walkRule;
            _senses = senses;
            _configuration = configuration;
            _random = random;
        }

        public override string DebugText =>
            Status == BtStatus.Running
                ? string.Format(CultureInfo.InvariantCulture, _isResting ? REST_TEXT : WALK_TEXT, _stayUntil - Clock.ElapsedSeconds)
                : string.Empty;

        protected override void OnStart() {
            _stayUntil = Clock.ElapsedSeconds
                + _walkRule.PickRestSeconds(_configuration.StayMinSeconds, _configuration.StayMaxSeconds, _random);
            StartWalk();
        }

        protected override BtStatus OnRun(float deltaTime) {
            if (_body.TryGetIsland(_body.CurrentIsland, out _) == false)
                return BtStatus.Success;

            return _isResting ? Rest() : Walk();
        }

        protected override void OnStop() =>
            _body.Controls.SetWish(Vector3.zero);

        private BtStatus Walk() {
            Vector3 position = _body.Position;
            if (_walkRule.HasArrived(position, _spot, _configuration.ArriveDistance) || Clock.ElapsedSeconds >= _phaseUntil) {
                StartRest();
                return BtStatus.Running;
            }

            Vector3 direction = _spot - position;
            direction.y = 0f;
            direction.Normalize();
            _body.Controls.SetWish(direction * _configuration.WalkSpeedShare);
            _body.Driver.LookAlong(direction);
            return BtStatus.Running;
        }

        private BtStatus Rest() {
            Vector3 position = _body.Position;
            if (_senses.TryFindNearestPlayer(position, _configuration.WatchDistance, out Vector3 player))
                _body.Driver.LookAlong(player - position);

            if (Clock.ElapsedSeconds < _phaseUntil)
                return BtStatus.Running;

            if (Clock.ElapsedSeconds >= _stayUntil)
                return BtStatus.Success;

            StartWalk();
            return BtStatus.Running;
        }

        private void StartWalk() {
            _isResting = false;
            _phaseUntil = Clock.ElapsedSeconds + _configuration.WalkGiveUpSeconds;
            if (_body.TryGetIsland(_body.CurrentIsland, out PiratePatrolIsland island) == false
                || island.TryPickSpot(_random, out _spot) == false)
                StartRest();
        }

        private void StartRest() {
            _isResting = true;
            _phaseUntil = Clock.ElapsedSeconds
                + _walkRule.PickRestSeconds(_configuration.RestMinSeconds, _configuration.RestMaxSeconds, _random);
            _body.Controls.SetWish(Vector3.zero);
        }
    }
}
