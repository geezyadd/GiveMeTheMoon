using Features.FlybyModule.Scripts.Core;
using Features.FlybyModule.Scripts.Network;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.FlybyModule.Scripts.Server {
    // Server: the one passing ship of the flight. Spawned through the container so it gets the ship's position source;
    // Mirror destroys it with the server, which HasShip sees as gone.
    public sealed class FlybyServer {
        private readonly IInstantiator _instantiator;
        private FlybyShip _ship;

        public bool HasShip => _ship != null;
        public bool IsDone => _ship != null && _ship.Path.IsDone(_ship.ElapsedSeconds);

        public FlybyServer(IInstantiator instantiator) =>
            _instantiator = instantiator;

        public void Spawn(GameObject prefab, FlybyPath path, Vector3 shipPosition) {
            GameObject instance = _instantiator.InstantiatePrefab(prefab, shipPosition + path.StartOffset,
                Quaternion.LookRotation(path.RelativeVelocity), null);
            _ship = instance.GetComponent<FlybyShip>();
            _ship.ServerSetup(path, NetworkTime.time);
            NetworkServer.Spawn(instance);
        }

        public void Despawn() {
            if (_ship != null && NetworkServer.active)
                NetworkServer.Destroy(_ship.gameObject);

            _ship = null;
        }
    }
}
