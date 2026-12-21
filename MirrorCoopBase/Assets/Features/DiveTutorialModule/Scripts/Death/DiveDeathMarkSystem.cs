using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Models;
using Features.DiveModule.Death;
using Features.PlayerLifeModule.Scripts;
using Features.UpgradeModule;
using UnityEngine;
using Zenject;

namespace Features.DiveTutorialModule.Death {
    // Each peer remembers where its own player died in a dive and marks the place once the player is back, while
    // crystals still hang there (DiveDroppedCrystals): until they get there, someone takes the crystals, or they have not
    // flown that way for a while. The time stands while a window (the shop) is open.
    public sealed class DiveDeathMarkSystem : ITickable {
        private readonly DiveDeathMarkModel _mark;
        private readonly DiveTutorialConfiguration _configuration;
        private readonly IPlayerBodyRegistry _bodies;
        private readonly PlayerControlBlockModel _controlBlock;
        private readonly UpgradeRunModel _run;
        private readonly DiveCrystalDropsModel _drops;
        private readonly DiveDeathMarkPatience _patience = new();

        private PlayerLifeBody _body;
        private CharacterMovableBase _movable;
        private bool _wasDead;

        public DiveDeathMarkSystem(DiveDeathMarkModel mark, DiveTutorialConfiguration configuration,
            IPlayerBodyRegistry bodies, PlayerControlBlockModel controlBlock, UpgradeRunModel run,
            DiveCrystalDropsModel drops) {
            _mark = mark;
            _configuration = configuration;
            _bodies = bodies;
            _controlBlock = controlBlock;
            _run = run;
            _drops = drops;
        }

        public void Tick() {
            PlayerLifeBody body = _bodies.LocalBody;
            if (body != _body || body == null)
                Forget(body);

            if (_run.IsOn == false || _body == null || _body.Life == null) {
                Forget(_body);
                return;
            }

            bool isDead = _body.LifeState == PlayerLifeState.Dead;
            Vector3 position = _movable.DrivenBody.Position;
            if (isDead)
                _patience.Reset();

            _mark.Set(DiveDeathMarkRule.Next(_mark.Place, isDead, _wasDead, position, _configuration.DeathMarkArrivedDistance,
                IsWorthGoing(position)), isDead == false && _controlBlock.IsBlocked == false);
            _wasDead = isDead;
        }

        private bool IsWorthGoing(Vector3 position) {
            if (_mark.Place.HasValue == false)
                return false;

            Vector3 place = _mark.Place.Value;
            if (_controlBlock.IsBlocked == false)
                _patience.Step(place - position, _movable.DrivenBody.Velocity, _configuration.DeathMarkHeadingDegrees, Time.deltaTime);

            return _drops.HasNear(place, _configuration.DeathMarkDropDistance)
                   && _patience.IdleSeconds < _configuration.DeathMarkIdleSeconds;
        }

        private void Forget(PlayerLifeBody body) {
            _body = body;
            _movable = body != null ? body.GetComponent<CharacterMovableBase>() : null;
            _wasDead = false;
            _mark.Set(null, false);
        }
    }
}
