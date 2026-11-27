using System.Collections.Generic;
using Features.PirateModule.Core;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PirateModule.Island {
    // Stands in LobbyScene on the pirate island: its walk points. The server spawns the pirates on it when the lobby's
    // scene objects start on the server (the host starting, or the crew coming back to the lobby).
    public sealed class PirateIsland : NetworkBehaviour {
        [SerializeField] private PirateWalkPoint[] _walkPoints;

        private IPirateSpawnService _pirateSpawnService;

        public IReadOnlyList<PirateWalkPoint> WalkPoints => _walkPoints;

        [Inject]
        private void InjectDependencies(IPirateSpawnService pirateSpawnService) =>
            _pirateSpawnService = pirateSpawnService;

        public override void OnStartServer() =>
            _pirateSpawnService.ServerSpawnOn(this);
    }
}
