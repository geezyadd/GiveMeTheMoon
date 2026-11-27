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

        // The world bounds of the island's rocks (its solid colliders): what a pirate flying back has to go around.
        public Bounds RockBounds() {
            Collider[] colliders = GetComponentsInChildren<Collider>();
            Bounds bounds = new(transform.position, Vector3.zero);
            bool hasAny = false;
            foreach (Collider rock in colliders) {
                if (rock.isTrigger || rock.enabled == false)
                    continue;

                if (hasAny)
                    bounds.Encapsulate(rock.bounds);
                else
                    bounds = rock.bounds;
                hasAny = true;
            }

            return bounds;
        }

        [Inject]
        private void InjectDependencies(IPirateSpawnService pirateSpawnService) =>
            _pirateSpawnService = pirateSpawnService;

        public override void OnStartServer() =>
            _pirateSpawnService.ServerSpawnOn(this);
    }
}
