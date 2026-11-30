using System.Collections.Generic;
using Features.PirateModule.Core;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PirateModule.Island {
    // Stands on the pirates' home island (in LobbyScene, on a point of interest's platform): its walk points (where
    // pirates appear) and the islands of the pirates' patrol (this one among them). With no
    // wake distance the server spawns the pirates when it starts (the host starting, the crew coming back to the
    // lobby); with one (the points: several stand in the field and every pirate is a simulated ragdoll) they are there
    // only while the ship or a player is near (PirateIslandWakeSystem). They go with the island too.
    public sealed class PirateIsland : NetworkBehaviour {
        [SerializeField] private PirateWalkPoint[] _walkPoints;
        [Tooltip("The islands the pirates patrol (their roots; the rocks are their children). This island too.")]
        [SerializeField] private Transform[] _patrolIslands;

        [Tooltip("Off: the pirates of this island carry no weapon, so they never shoot.")]
        [SerializeField] private bool _hasWeapons = true;

        [Tooltip("The pirates go for a player this close, meters: they fly to the player's island and shoot, also on the way. 0: they only shoot at one near them while they rest on their patrol.")]
        [SerializeField, Min(0f)] private float _attackDistance;

        [Tooltip("The pirates appear once the ship or a player is this close, meters, and go once all are SleepDistance away. 0: always there.")]
        [SerializeField, Min(0f)] private float _wakeDistance;
        [Tooltip("The pirates go once the ship and every player are this far, meters; more than WakeDistance.")]
        [SerializeField, Min(0f)] private float _sleepDistance;

        private IPirateSpawnService _pirateSpawnService;
        private PirateIslandRegistry _pirateIslandRegistry;
        private List<PiratePatrolIsland> _patrol;

        public IReadOnlyList<PirateWalkPoint> WalkPoints => _walkPoints;
        public bool HasWeapons => _hasWeapons;
        public float AttackDistance => _attackDistance;
        public float WakeDistance => _wakeDistance;
        public float SleepDistance => Mathf.Max(_wakeDistance, _sleepDistance);
        // Server: its pirates are there, or come back after a death.
        public bool IsAwake { get; private set; }

        [Inject]
        private void InjectDependencies(IPirateSpawnService pirateSpawnService, PirateIslandRegistry pirateIslandRegistry) {
            _pirateSpawnService = pirateSpawnService;
            _pirateIslandRegistry = pirateIslandRegistry;
        }

        public override void OnStartServer() {
            if (_wakeDistance > 0f)
                _pirateIslandRegistry.Add(this);
            else
                ServerWake();
        }

        public override void OnStopServer() =>
            _pirateIslandRegistry.Remove(this);

        [Server]
        public void ServerWake() {
            // A point may have moved with the world since its pirates were last there.
            _patrol = null;
            IsAwake = true;
            _pirateSpawnService.ServerSpawnOn(this);
        }

        // Its pirates are removed with those of the islands that are gone (PirateCleanupSystem).
        [Server]
        public void ServerSleep() =>
            IsAwake = false;

        // The patrol islands with their bounds, made once per wake (a world shift, which moves
        // a point, puts its pirates to sleep first); this island is in it.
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
