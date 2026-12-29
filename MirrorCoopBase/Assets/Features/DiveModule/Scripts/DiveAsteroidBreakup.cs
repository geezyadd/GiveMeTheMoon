using Features.ShipModule.Scripts.Overboard;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace Features.DiveModule {
    // The smaller rocks a broken rock falls apart into, by its size class, on the server: they have no
    // veins whatever their kind, start a little inside each other, are pushed apart and keep the speed the rock had. Its crystals are DiveCrystalBurst's.
    public sealed class DiveAsteroidBreakup : MonoBehaviour {
        [SerializeField] private DiveAsteroidSpawner _spawner;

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

            SpawnShards(sizeClass, rock.transform.localScale.x, body.worldCenterOfMass, Random.rotationUniform, drift);
        }

        private void SpawnShards(in DiveAsteroidSizeClass sizeClass, float rockSize, Vector3 centre, Quaternion turn,
            Vector3 drift) {
            int shardClass = _configuration.FindSizeClass(sizeClass.ShardClassName);
            if (shardClass < 0)
                return;

            DiveAsteroidSizeClass shard = _configuration.SizeClasses[shardClass];
            for (int i = 0; i < sizeClass.ShardCount; i++) {
                Vector3 outward = turn * DiveAsteroidBreakupLayout.ShardDirection(i, sizeClass.ShardCount);
                float size = DiveAsteroidBreakupLayout.ShardSize(Random.Range(shard.MinSize, shard.MaxSize), rockSize,
                    _configuration.MaxShardShare);
                float distance = DiveAsteroidBreakupLayout.ShardDistance(size, sizeClass.ShardCount,
                    _configuration.ShardOverlap);
                Rigidbody body = _spawner.ServerSpawn(new DiveAsteroidPlacement(centre + outward * distance, size,
                    Random.rotationUniform, Random.Range(0, int.MaxValue), shardClass, DiveAsteroidPlacement.NO_VEINS));
                if (body != null)
                    Launch(body, drift + outward * _configuration.ShardSpeed);
            }
        }

        private void Launch(Rigidbody body, Vector3 velocity) {
            _looseBodyDrift.ServerStartDrift(body);
            body.maxDepenetrationVelocity = _configuration.ShardPushApartSpeed;
            body.linearVelocity = velocity;
        }
    }
}
