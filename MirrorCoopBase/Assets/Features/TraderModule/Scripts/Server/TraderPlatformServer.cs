using Mirror;
using UnityEngine;
using Zenject;

namespace Features.TraderModule.Scripts.Server {
    // Server: the one trader's island of the flight. Spawned through the container, so its overboard area registers
    // and the kiosk gets its services; the pose travels in the spawn message. Mirror destroys it with the server, which
    // HasPlatform sees as gone.
    public sealed class TraderPlatformServer {
        private readonly IInstantiator _instantiator;
        private GameObject _platform;

        public bool HasPlatform => _platform != null;
        public Vector3 Position => _platform.transform.position;

        public TraderPlatformServer(IInstantiator instantiator) =>
            _instantiator = instantiator;

        public void Spawn(GameObject prefab, Pose pose) {
            GameObject instance = _instantiator.InstantiatePrefab(prefab, pose.position, pose.rotation, null);
            NetworkServer.Spawn(instance);
            _platform = instance;
        }

        public void Despawn() {
            if (_platform != null && NetworkServer.active)
                NetworkServer.Destroy(_platform);

            _platform = null;
        }

        public void Shift(Vector3 delta) {
            if (_platform != null)
                _platform.transform.position += delta;
        }
    }
}
