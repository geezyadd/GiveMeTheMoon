using System.Collections.Generic;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlayerLifeModule.Scripts {
    // Server: brings every dead player back at the scene's respawn place after the delay.
    public sealed class PlayerRespawnSystem : ITickable {
        private readonly IPlayerBodyRegistry _playerBodyRegistry;
        private readonly IPlayerLifeReviver _reviver;
        private readonly PlayerRespawnModel _respawnModel;
        private readonly PlayerLifeConfiguration _configuration;
        private readonly Dictionary<PlayerLifeBody, float> _respawnTimes = new();

        public PlayerRespawnSystem(IPlayerBodyRegistry playerBodyRegistry, IPlayerLifeReviver reviver,
            PlayerRespawnModel respawnModel, PlayerLifeConfiguration configuration) {
            _playerBodyRegistry = playerBodyRegistry;
            _reviver = reviver;
            _respawnModel = respawnModel;
            _configuration = configuration;
        }

        public void Tick() {
            if (NetworkServer.active == false || _respawnModel.IsOn == false) {
                _respawnTimes.Clear();
                return;
            }

            IReadOnlyList<PlayerLifeBody> bodies = _playerBodyRegistry.ServerBodies;
            for (int i = 0; i < bodies.Count; i++)
                Advance(bodies[i]);
        }

        private void Advance(PlayerLifeBody body) {
            if (body.LifeState != PlayerLifeState.Dead) {
                _respawnTimes.Remove(body);
                return;
            }

            if (_respawnTimes.TryGetValue(body, out float time) == false) {
                _respawnTimes.Add(body, Time.time + _configuration.RespawnDelay);
                return;
            }

            if (Time.time >= time)
                _reviver.ServerReviveAt(body.Key, _respawnModel.Place.TakePose(body));
        }
    }
}
