using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Models;
using Features.PlayerLifeModule.Scripts;
using Features.UpgradeModule;
using Zenject;

namespace Features.DiveTutorialModule.Death {
    // Each peer remembers where its own player died in a dive and marks the place once the player is back, until they
    // get there. What they carried hangs there (DiveDroppedCrystals).
    public sealed class DiveDeathMarkSystem : ITickable {
        private readonly DiveDeathMarkModel _mark;
        private readonly DiveTutorialConfiguration _configuration;
        private readonly IPlayerBodyRegistry _bodies;
        private readonly PlayerControlBlockModel _controlBlock;
        private readonly UpgradeRunModel _run;

        private PlayerLifeBody _body;
        private CharacterMovableBase _movable;
        private bool _wasDead;

        public DiveDeathMarkSystem(DiveDeathMarkModel mark, DiveTutorialConfiguration configuration,
            IPlayerBodyRegistry bodies, PlayerControlBlockModel controlBlock, UpgradeRunModel run) {
            _mark = mark;
            _configuration = configuration;
            _bodies = bodies;
            _controlBlock = controlBlock;
            _run = run;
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
            _mark.Set(DiveDeathMarkRule.Next(_mark.Place, isDead, _wasDead, _movable.DrivenBody.Position,
                _configuration.DeathMarkArrivedDistance), isDead == false && _controlBlock.IsBlocked == false);
            _wasDead = isDead;
        }

        private void Forget(PlayerLifeBody body) {
            _body = body;
            _movable = body != null ? body.GetComponent<CharacterMovableBase>() : null;
            _wasDead = false;
            _mark.Set(null, false);
        }
    }
}
