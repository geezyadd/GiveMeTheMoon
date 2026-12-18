using System;
using Features.ShipModule.Scripts.Overboard;
using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;
using Random = UnityEngine.Random;

namespace Features.DiveModule {
    // What a broken rock leaves, by its size class, on the server: smaller rocks flying apart and loose crystals flying
    // out between them. Everything keeps the speed the rock had.
    public sealed class DiveAsteroidBreakup : MonoBehaviour {
        // Pieces that still touch are pushed apart no faster than this, so they never shoot away.
        private const float MAX_PUSH_APART_SPEED = 1.5f;

        [SerializeField] private DiveAsteroidSpawner _spawner;
        [Tooltip("The crystal prefabs, 1 m long each; each needs a network identity.")]
        [SerializeField] private Rigidbody[] _crystals = Array.Empty<Rigidbody>();

        private DiveAsteroidFieldConfiguration _configuration;
        private ILooseBodyDrift _looseBodyDrift;

        [Inject]
        private void InjectDependencies(DiveAsteroidFieldConfiguration configuration, ILooseBodyDrift looseBodyDrift) {
            _configuration = configuration;
            _looseBodyDrift = looseBodyDrift;
        }

        public void ServerFallApart(DiveAsteroidHealth rock) {
            if (rock.TryGetComponent(out DiveAsteroid asteroid) == false ||
                asteroid.TryGetSizeClass(out DiveAsteroidSizeClass sizeClass) == false)
                return;

            var body = rock.GetComponent<Rigidbody>();
            Vector3 drift = body.isKinematic ? Vector3.zero : body.linearVelocity;
            // The rock is removed only at the end of the frame: until then its pieces must not hit it.
            body.detectCollisions = false;

            Quaternion turn = Random.rotationUniform;
            SpawnShards(sizeClass, body.worldCenterOfMass, turn, drift);
            SpawnCrystals(sizeClass, body.worldCenterOfMass, turn, rock.transform.localScale.x, drift);
        }

        private void SpawnShards(in DiveAsteroidSizeClass sizeClass, Vector3 centre, Quaternion turn, Vector3 drift) {
            int shardClass = _configuration.FindSizeClass(sizeClass.ShardClassName);
            if (shardClass < 0)
                return;

            DiveAsteroidSizeClass shard = _configuration.SizeClasses[shardClass];
            for (int i = 0; i < sizeClass.ShardCount; i++) {
                Vector3 outward = turn * DiveAsteroidBreakupLayout.ShardDirection(i, sizeClass.ShardCount);
                float size = Random.Range(shard.MinSize, shard.MaxSize);
                float distance = DiveAsteroidBreakupLayout.ShardDistance(size, sizeClass.ShardCount);
                Rigidbody body = _spawner.ServerSpawn(new DiveAsteroidPlacement(centre + outward * distance, size,
                    Random.rotationUniform, Random.Range(0, int.MaxValue), shardClass));
                if (body != null)
                    Launch(body, drift + outward * _configuration.ShardSpeed);
            }
        }

        private void SpawnCrystals(in DiveAsteroidSizeClass sizeClass, Vector3 centre, Quaternion turn, float rockSize,
            Vector3 drift) {
            if (_crystals.Length == 0)
                return;

            for (int i = 0; i < sizeClass.CrystalCount; i++) {
                Vector3 outward = turn * DiveAsteroidBreakupLayout.CrystalDirection(i, sizeClass.CrystalCount);
                Rigidbody crystal = Instantiate(_crystals[Random.Range(0, _crystals.Length)],
                    centre + outward * (rockSize * 0.4f), Random.rotationUniform);
                crystal.transform.localScale =
                    Vector3.one * Random.Range(sizeClass.CrystalLength.x, sizeClass.CrystalLength.y);
                SceneManager.MoveGameObjectToScene(crystal.gameObject, gameObject.scene);
                NetworkServer.Spawn(crystal.gameObject);
                Launch(crystal, drift + outward * (_configuration.CrystalSpeed * Random.Range(0.6f, 1f)));
                crystal.angularVelocity = Random.insideUnitSphere *
                    (_configuration.CrystalSpinDegreesPerSecond * Mathf.Deg2Rad);
            }
        }

        private void Launch(Rigidbody body, Vector3 velocity) {
            _looseBodyDrift.ServerStartDrift(body);
            body.maxDepenetrationVelocity = MAX_PUSH_APART_SPEED;
            body.linearVelocity = velocity;
        }
    }
}
