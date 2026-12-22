using System;
using Features.DiveModule.Veins;
using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace Features.DiveModule {
    // Makes the dive's rocks on the server: the field's and the smaller ones a broken rock falls apart into. A size
    // class with its own shape set gets a prefab of that set, every other one a common shape.
    public sealed class DiveAsteroidSpawner : MonoBehaviour {
        [Tooltip("The common asteroid prefabs, one per rock shape; each needs a DiveAsteroid and a network identity.")]
        [SerializeField] private DiveAsteroid[] _shapes = Array.Empty<DiveAsteroid>();
        [Tooltip("The size classes with their own prefabs.")]
        [SerializeField] private DiveAsteroidShapeSet[] _shapeSets = Array.Empty<DiveAsteroidShapeSet>();
        [SerializeField] private DiveAsteroidBreakup _breakup;
        [SerializeField] private DiveCrystalReward _reward;

        private DiveAsteroidFieldConfiguration _configuration;

        // How many common shapes a placement's shape index is picked from.
        public int ShapeCount => _shapes.Length;

        [Inject]
        private void InjectDependencies(DiveAsteroidFieldConfiguration configuration) =>
            _configuration = configuration;

        // The spawned rock's body, or null when the size class has no prefab.
        public Rigidbody ServerSpawn(DiveAsteroidPlacement placement) {
            DiveAsteroid[] shapes = ShapesOf(placement.SizeClassIndex);
            if (shapes.Length == 0)
                return null;

            // The prefab's ZenAutoInjecter injects it, here and on every client.
            int shapeIndex = placement.ShapeIndex % shapes.Length;
            DiveAsteroid asteroid = Instantiate(shapes[shapeIndex], placement.Position,
                placement.Rotation);
            asteroid.transform.localScale = Vector3.one * placement.Size;
            asteroid.ServerSetKind(placement.SizeClassIndex, shapeIndex);
            if (placement.VeinVariant != DiveAsteroidPlacement.ANY_VEINS && asteroid.TryGetComponent(out DiveRockVeins veins))
                veins.ServerSetVariant(placement.VeinVariant);
            if (asteroid.TryGetComponent(out DiveAsteroidHealth health)) {
                health.ServerBroken += _breakup.ServerFallApart;
                health.ServerBroken += _reward.ServerPay;
            }
            // The lobby may still be the active scene on the field's first frame: the rocks belong to this scene.
            SceneManager.MoveGameObjectToScene(asteroid.gameObject, gameObject.scene);
            NetworkServer.Spawn(asteroid.gameObject);
            return asteroid.GetComponent<Rigidbody>();
        }

        // The prefabs of a size class, on every peer.
        public DiveAsteroid[] ShapesOf(int sizeClassIndex) {
            string className = _configuration.SizeClasses[sizeClassIndex].Name;
            foreach (DiveAsteroidShapeSet set in _shapeSets) {
                if (set.SizeClassName == className)
                    return set.Shapes;
            }

            return _shapes;
        }
    }
}
