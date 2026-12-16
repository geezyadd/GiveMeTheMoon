using System.Collections.Generic;
using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace Features.DiveModule {
    // The dive scene's asteroids: the server lays the field out around this object and spawns them once, when the
    // scene starts. Late joiners get them as spawned objects. Spawned on the first frame both the server side and the
    // injection are there: Mirror starts a scene object before the scene's context has injected it, and Start runs
    // before Mirror has spawned it.
    public sealed class DiveAsteroidField : NetworkBehaviour {
        [Tooltip("The asteroid prefabs, one per rock shape; each needs a DiveAsteroid and a network identity.")]
        [SerializeField] private DiveAsteroid[] _shapes = System.Array.Empty<DiveAsteroid>();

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
            if (_shapes.Length == 0)
                return;

            List<DiveAsteroidPlacement> placements = _layout.Build(_configuration, transform.position, _shapes.Length);
            foreach (DiveAsteroidPlacement placement in placements)
                Spawn(placement);
        }

        private void Spawn(DiveAsteroidPlacement placement) {
            // The prefab's ZenAutoInjecter injects it, here and on every client.
            GameObject asteroid = Instantiate(_shapes[placement.ShapeIndex].gameObject, placement.Position,
                placement.Rotation);
            asteroid.transform.localScale = Vector3.one * placement.Size;
            asteroid.GetComponent<DiveAsteroid>().ServerSetSizeClass(placement.SizeClassIndex);
            // The lobby may still be the active scene on this frame: the asteroids belong to the field's scene.
            SceneManager.MoveGameObjectToScene(asteroid, gameObject.scene);
            NetworkServer.Spawn(asteroid);
        }
    }
}
