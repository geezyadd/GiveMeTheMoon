using System.Globalization;
using Features.BehaviourTreeModule;
using Features.PirateModule.Configuration;
using Features.PirateModule.Core;
using Features.PirateModule.Island;
using UnityEngine;

namespace Features.PirateModule.Brain {
    // A pirate's time on the island it stands on: for a random stay time it walks to random spots on the island and
    // rests at each a moment, turning to (and shooting at, PirateGunner) the nearest player within its watch distance while it rests. Success when the
    // stay is over (at the end of a rest) and no player stands on its island; also at once when it stands on no patrol
    // island. While it has a player in range and in sight it rests on (it does not walk away from a fight). A player on
    // its island keeps it there past the stay: it goes back to patrolling only once they have left the island.
    // On an attacking island a player near enough (PirateHunt) ends all that: it stands and shoots while it has them in
    // range and in sight, else closes in on its island up to the edge, or ends the stay to fly to theirs.
    public sealed class PirateStayNode : BtNode {
        private const string WALK_TEXT = "walk, stay {0:0} s left";
        private const string REST_TEXT = "rest, stay {0:0} s left";

        private const string ATTACK_TEXT = "attack";
        // After a landing it looks around this long before it flies on after a player, seconds.
        private const double CHASE_DELAY_SECONDS = 2.0;
        // It closes in on a player up to this far, meters, and looks this far ahead for the island's edge.
        private const float CLOSE_DISTANCE = 6f;
        private const float EDGE_LOOK_AHEAD = 1.5f;
        private const float EDGE_LOOK_HEIGHT = 1f;

        private readonly PirateBrainBody _body;
        private readonly IPirateWalkRule _walkRule;
        private readonly PirateSenses _senses;
        private readonly PirateGunner _gunner;
        private readonly PirateHunt _hunt;
        private readonly PirateConfiguration _configuration;
        private readonly System.Random _random;

        private double _stayUntil;
        private bool _isResting;
        private Vector3 _spot;
        private double _phaseUntil;
        private double _chaseAfter;
        private bool _isAttacking;

        public PirateStayNode(string name, PirateBrainBody body, IPirateWalkRule walkRule, PirateSenses senses,
            PirateGunner gunner, PirateHunt hunt, PirateConfiguration configuration, System.Random random) : base(name) {
            _body = body;
            _walkRule = walkRule;
            _senses = senses;
            _gunner = gunner;
            _hunt = hunt;
            _configuration = configuration;
            _random = random;
        }

        public override string DebugText =>
            Status != BtStatus.Running ? string.Empty
                : _isAttacking ? ATTACK_TEXT
                : string.Format(CultureInfo.InvariantCulture, _isResting ? REST_TEXT : WALK_TEXT, _stayUntil - Clock.ElapsedSeconds);

        protected override void OnStart() {
            _stayUntil = Clock.ElapsedSeconds
                + _walkRule.PickRestSeconds(_configuration.StayMinSeconds, _configuration.StayMaxSeconds, _random);
            _chaseAfter = Clock.ElapsedSeconds + CHASE_DELAY_SECONDS;
            _isAttacking = false;
            StartWalk();
        }

        protected override BtStatus OnRun(float deltaTime) {
            if (_body.TryGetIsland(_body.CurrentIsland, out PiratePatrolIsland island) == false)
                return BtStatus.Success;

            if (_hunt.TryFindPrey(out Vector3 prey)) {
                _isAttacking = true;
                return Attack(island, prey);
            }

            if (_isAttacking) {
                _isAttacking = false;
                StartWalk();
            }

            return _isResting ? Rest() : Walk();
        }

        protected override void OnStop() =>
            _body.Controls.SetWish(Vector3.zero);

        private BtStatus Attack(PiratePatrolIsland island, Vector3 prey) {
            if (_hunt.Shoot(prey, Clock.ElapsedSeconds)) {
                _body.Controls.SetWish(Vector3.zero);
                return BtStatus.Running;
            }

            if (Clock.ElapsedSeconds >= _chaseAfter && _hunt.IslandOf(prey) != _body.CurrentIsland)
                return BtStatus.Success;

            Vector3 direction = prey - _body.Position;
            direction.y = 0f;
            float distance = direction.magnitude;
            _body.Driver.LookAlong(direction);
            direction.Normalize();
            bool canStep = distance > CLOSE_DISTANCE
                && island.HasRockBelow(_body.Position + direction * EDGE_LOOK_AHEAD + Vector3.up * EDGE_LOOK_HEIGHT);
            _body.Controls.SetWish(canStep ? direction * _configuration.WalkSpeedShare : Vector3.zero);
            return BtStatus.Running;
        }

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
            bool isEngaged = false;
            if (_senses.TryFindNearestPlayer(position, _configuration.WatchDistance, out Vector3 player)) {
                _body.Driver.LookAlong(player - position);
                isEngaged = _gunner.AimAndShoot(player, Clock.ElapsedSeconds);
            }

            // A player on its island keeps it here past the stay; it flies on only once they have left.
            if (Clock.ElapsedSeconds >= _stayUntil && IsPlayerOnIsland() == false)
                return BtStatus.Success;

            // A player in range and in sight keeps it standing and shooting instead of walking on.
            if (Clock.ElapsedSeconds < _phaseUntil || isEngaged)
                return BtStatus.Running;

            StartWalk();
            return BtStatus.Running;
        }

        private bool IsPlayerOnIsland() =>
            _body.TryGetIsland(_body.CurrentIsland, out PiratePatrolIsland island) && _senses.IsAnyPlayerOn(island);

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
