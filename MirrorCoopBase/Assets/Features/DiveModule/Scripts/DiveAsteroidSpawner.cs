using System;
using System.Collections.Generic;
using System.Linq;
using Features.DiveModule.Pooling;
using Features.DiveModule.Veins;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule {
    // Makes the dive's rocks on the server: the field's and the smaller ones a broken rock falls apart into. A size
    // class with its own shape set gets a prefab of that set, every other one a common shape. The rocks come out of the pool
    // (DiveRockPool), on the clients too.
    public sealed class DiveAsteroidSpawner : MonoBehaviour {
        [Tooltip("The common asteroid prefabs, one per rock shape; each needs a DiveAsteroid and a network identity.")]
        [SerializeField] private DiveAsteroid[] _shapes = Array.Empty<DiveAsteroid>();
        [Tooltip("The size classes with their own prefabs.")]
        [SerializeField] private DiveAsteroidShapeSet[] _shapeSets = Array.Empty<DiveAsteroidShapeSet>();
        [SerializeField] private DiveAsteroidBreakup _breakup;
        [SerializeField] private DiveCrystalReward _reward;

        private DiveAsteroidFieldConfiguration _configuration;
        private DiveRockPool _pool;
        private DiveRockClientSpawns _clientSpawns;

        // How many common shapes a placement's shape index is picked from.
        public int ShapeCount => _shapes.Length;

        [Inject]
        private void InjectDependencies(DiveAsteroidFieldConfiguration configuration, DiveRockPool pool) {
            _configuration = configuration;
            _pool = pool;
        }

        // Before the first rock comes from the server.
        private void Awake() {
            if (NetworkServer.active || NetworkClient.active == false)
                return;

            _clientSpawns = new DiveRockClientSpawns(_pool, gameObject.scene);
            _clientSpawns.Begin(AllShapes());
        }

        private void Start() {
            int[] counts = DiveRockStockRule.CountsOf(_configuration.SizeClasses, _configuration.PreparedRockFalls);
            for (int sizeClass = 0; sizeClass < counts.Length; sizeClass++) {
                DiveAsteroid[] shapes = ShapesOf(sizeClass);
                foreach (DiveAsteroid shape in shapes)
                    _pool.Prepare(shape, Mathf.CeilToInt((float)counts[sizeClass] / shapes.Length), gameObject.scene);
            }
        }

        private void OnDestroy() {
            _clientSpawns?.End();
            _pool?.Clear();
        }

        // The spawned rock's body, or null when the size class has no prefab.
        public Rigidbody ServerSpawn(DiveAsteroidPlacement placement) {
            DiveAsteroid[] shapes = ShapesOf(placement.SizeClassIndex);
            if (shapes.Length == 0)
                return null;

            int shapeIndex = placement.ShapeIndex % shapes.Length;
            DiveAsteroid asteroid = _pool.Take(shapes[shapeIndex], placement.Position, placement.Rotation,
                placement.Size, gameObject.scene);
            asteroid.ServerSetKind(placement.SizeClassIndex, shapeIndex);
            if (placement.VeinVariant != DiveAsteroidPlacement.ANY_VEINS && asteroid.TryGetComponent(out DiveRockVeins veins))
                veins.ServerSetVariant(placement.VeinVariant);
            if (asteroid.TryGetComponent(out DiveAsteroidHealth health)) {
                health.ServerBroken += _breakup.ServerFallApart;
                health.ServerBroken += _reward.ServerPay;
            }
            NetworkServer.Spawn(asteroid.gameObject);
            return asteroid.GetComponent<Rigidbody>();
        }

        // The rock is gone for everyone; its object waits for the next one.
        public void ServerRemove(DiveAsteroidHealth rock) =>
            _pool.ServerRemove(rock);

        private IEnumerable<DiveAsteroid> AllShapes() =>
            _shapeSets.SelectMany(set => set.Shapes).Concat(_shapes).Distinct();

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
