using System.Collections.Generic;
using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Features.DiveModule.Pooling {
    // A client's rocks come out of its own pool and go back there when the server takes them away. Not on the host: its rocks are
    // the server's, which does both by itself.
    public sealed class DiveRockClientSpawns {
        private readonly List<DiveAsteroid> _prefabs = new();
        private readonly DiveRockPool _pool;
        private readonly Scene _scene;

        public DiveRockClientSpawns(DiveRockPool pool, Scene scene) {
            _pool = pool;
            _scene = scene;
        }

        public void Begin(IEnumerable<DiveAsteroid> prefabs) {
            foreach (DiveAsteroid prefab in prefabs) {
                // The network manager has registered it as one to instantiate.
                NetworkClient.UnregisterPrefab(prefab.gameObject);
                NetworkClient.RegisterPrefab(prefab.gameObject,
                    message => _pool.Take(prefab, message.position, message.rotation, message.scale.x, _scene).gameObject,
                    Remove);
                _prefabs.Add(prefab);
            }
        }

        public void End() {
            foreach (DiveAsteroid prefab in _prefabs) {
                NetworkClient.UnregisterPrefab(prefab.gameObject);
                NetworkClient.RegisterPrefab(prefab.gameObject);
            }

            _prefabs.Clear();
        }

        private void Remove(GameObject rock) {
            if (DiveRockPool.IsReusable(rock) && rock.TryGetComponent(out DiveAsteroid asteroid))
                _pool.Give(asteroid);
            else
                Object.Destroy(rock);
        }
    }
}
