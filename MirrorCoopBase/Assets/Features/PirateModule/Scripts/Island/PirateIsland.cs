using System.Collections.Generic;
using Features.PirateModule.Core;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PirateModule.Island {
    // Stands in LobbyScene on the pirate island: its walk points (where pirates appear) and the islands of the pirates'
    // patrol (this one among them). The server spawns the pirates on it when the lobby's scene objects start on the
    // server (the host starting, or the crew coming back to the lobby).
    public sealed class PirateIsland : NetworkBehaviour {
        [SerializeField] private PirateWalkPoint[] _walkPoints;
        [Tooltip("The islands the pirates patrol (their roots; the rocks are their children). This island too.")]
        [SerializeField] private Transform[] _patrolIslands;

        private IPirateSpawnService _pirateSpawnService;
        private List<PiratePatrolIsland> _patrol;

        public IReadOnlyList<PirateWalkPoint> WalkPoints => _walkPoints;

        [Inject]
        private void InjectDependencies(IPirateSpawnService pirateSpawnService) =>
            _pirateSpawnService = pirateSpawnService;

        public override void OnStartServer() =>
            _pirateSpawnService.ServerSpawnOn(this);

        // The patrol islands with their bounds, made once (the islands do not move); this island is in it.
        public IReadOnlyList<PiratePatrolIsland> PatrolIslands() {
            if (_patrol != null)
                return _patrol;

            _patrol = new List<PiratePatrolIsland>();
            bool hasHome = false;
            if (_patrolIslands != null)
                foreach (Transform island in _patrolIslands) {
                    if (island == null)
                        continue;

                    _patrol.Add(new PiratePatrolIsland(island));
                    hasHome |= island == transform;
                }

            if (hasHome == false)
                _patrol.Add(new PiratePatrolIsland(transform));
            return _patrol;
        }

        // The index of this island in PatrolIslands.
        public int HomeIndex() {
            IReadOnlyList<PiratePatrolIsland> islands = PatrolIslands();
            for (int i = 0; i < islands.Count; i++)
                if (islands[i].Name == name)
                    return i;

            return islands.Count - 1;
        }
    }
}
