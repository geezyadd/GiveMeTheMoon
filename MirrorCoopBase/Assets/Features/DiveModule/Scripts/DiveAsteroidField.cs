using System.Collections.Generic;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule {
    // The dive scene's asteroids: the server lays the field out around this object and spawns them once, when the
    // scene starts. Late joiners get them as spawned objects. Spawned on the first frame both the server side and the
    // injection are there: Mirror starts a scene object before the scene's context has injected it, and Start runs
    // before Mirror has spawned it. The spawner next to it makes the rocks.
    public sealed class DiveAsteroidField : NetworkBehaviour {
        [SerializeField] private DiveAsteroidSpawner _spawner;

        private readonly DiveAsteroidLayout _layout = new();
        private DiveAsteroidFieldConfiguration _configuration;
        private bool _isLaidOut;

        [Inject]
        private void InjectDependencies(DiveAsteroidFieldConfiguration configuration) =>
            _configuration = configuration;

        private void Update() {
            if (_isLaidOut || isServer == false || _configuration == null)
                return;

            _isLaidOut = true;
            List<DiveAsteroidPlacement> placements =
                _layout.Build(_configuration, transform.position, _spawner.ShapeCount);
            foreach (DiveAsteroidPlacement placement in placements)
                _spawner.ServerSpawn(placement);
        }
    }
}
