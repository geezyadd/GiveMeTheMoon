using System.Collections.Generic;
using Features.PirateModule.Configuration;
using Features.PirateModule.Core;
using Features.PirateModule.Island;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PirateModule.Systems {
    // Server: replaces the pirates that are gone. Each one's island gets a new pirate after the respawn time, at a free
    // walk point nobody can see; while there is none, it tries again every second. An island that
    // is gone or sleeps drops its waiting respawns (a sleeping one gets all its pirates when it wakes).
    public sealed class PirateRespawnSystem : IPirateRespawnQueue, ITickable {
        private const float RETRY_SECONDS = 1f;

        private readonly IPirateSpawnService _spawnService;
        private readonly PirateConfiguration _configuration;
        private readonly List<Pending> _pending = new();

        public PirateRespawnSystem(IPirateSpawnService spawnService, PirateConfiguration configuration) {
            _spawnService = spawnService;
            _configuration = configuration;
        }

        public void ServerSchedule(PirateIsland island) =>
            _pending.Add(new Pending(island, Time.time + _configuration.RespawnSeconds));

        public void Tick() {
            if (_pending.Count == 0)
                return;

            if (NetworkServer.active == false) {
                _pending.Clear();
                return;
            }

            for (int i = _pending.Count - 1; i >= 0; i--) {
                Pending pending = _pending[i];
                if (pending.Island == null || pending.Island.IsAwake == false) {
                    _pending.RemoveAt(i);
                    continue;
                }

                if (Time.time < pending.DueTime)
                    continue;

                if (_spawnService.ServerTrySpawnUnseen(pending.Island))
                    _pending.RemoveAt(i);
                else
                    _pending[i] = new Pending(pending.Island, Time.time + RETRY_SECONDS);
            }
        }

        private readonly struct Pending {
            public readonly PirateIsland Island;
            public readonly float DueTime;

            public Pending(PirateIsland island, float dueTime) {
                Island = island;
                DueTime = dueTime;
            }
        }
    }
}
