using System.Collections.Generic;
using Features.CharacterMovableModule.Scripts.Models;
using Features.PlayerLifeModule.Scripts;
using UnityEngine;

namespace Features.DiveTutorialModule.Crewmates {
    // The nearest crewmate who fainted and waits for this peer's player, while that player can fly there.
    public sealed class DiveFaintedCrewmateFinder {
        private readonly IPlayerBodyRegistry _bodies;
        private readonly PlayerControlBlockModel _controlBlock;

        public DiveFaintedCrewmateFinder(IPlayerBodyRegistry bodies, PlayerControlBlockModel controlBlock) {
            _bodies = bodies;
            _controlBlock = controlBlock;
        }

        public bool TryFind(out Vector3 place) {
            place = default;
            PlayerLifeBody local = _bodies.LocalBody;
            if (local == null || _controlBlock.IsBlocked)
                return false;

            float nearest = float.MaxValue;
            IReadOnlyList<PlayerLifeBody> bodies = _bodies.ClientBodies;
            for (int i = 0; i < bodies.Count; i++) {
                PlayerLifeBody body = bodies[i];
                if (body == null || body == local || body.Life == null || body.Life.IsFainted == false)
                    continue;

                float distance = Vector3.Distance(local.transform.position, body.transform.position);
                if (distance >= nearest)
                    continue;

                nearest = distance;
                place = body.transform.position;
            }

            return nearest < float.MaxValue;
        }
    }
}
