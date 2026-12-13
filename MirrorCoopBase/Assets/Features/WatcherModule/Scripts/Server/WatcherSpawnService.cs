using Features.ShipModule.Scripts;
using Features.WatcherModule.Configuration;
using Features.WatcherModule.Core;
using Mirror;
using UnityEngine;

namespace Features.WatcherModule.Server {
    // Server: a swarm appears on an arc around the cruising ship's bow, each watcher a child of the ship (its flight,
    // its sync and every peer's copy are in ship space, so it keeps up with the ship without lag); and goes away.
    public sealed class WatcherSpawnService : IWatcherSpawnService {
        private readonly WatcherConfiguration _watcherConfiguration;
        private readonly IWatcherShipSenses _watcherShipSenses;
        private readonly IWatcherHullRule _watcherHullRule;
        private readonly WatcherSwarmModel _watcherSwarmModel;

        public WatcherSpawnService(WatcherConfiguration watcherConfiguration, IWatcherShipSenses watcherShipSenses,
                                   IWatcherHullRule watcherHullRule, WatcherSwarmModel watcherSwarmModel) {
            _watcherConfiguration = watcherConfiguration;
            _watcherShipSenses = watcherShipSenses;
            _watcherHullRule = watcherHullRule;
            _watcherSwarmModel = watcherSwarmModel;
        }

        public bool ServerSpawnSwarm(int count) {
            if (_watcherShipSenses.TryGetShip(out ShipBase ship) == false || _watcherShipSenses.TryGetObstacle(out WatcherHullObstacle hull) == false)
                return false;

            _watcherSwarmModel.Begin();
            for (int i = 0; i < count; i++)
                Spawn(ship, hull, i, count);

            return true;
        }

        public void ServerRemoveAll() {
            for (int i = _watcherSwarmModel.Members.Count - 1; i >= 0; i--) {
                NetworkIdentity watcher = _watcherSwarmModel.Members[i];
                if (watcher != null)
                    NetworkServer.Destroy(watcher.gameObject);
                else
                    _watcherSwarmModel.Remove(watcher);
            }
        }

        private void Spawn(ShipBase ship, in WatcherHullObstacle hull, int index, int count) {
            Vector3 position = _watcherHullRule.SpawnPoint(index, count, hull, _watcherConfiguration.SpawnDistance,
                _watcherConfiguration.SpawnHeight, _watcherConfiguration.SpawnArcDegrees);
            Vector3 toShip = hull.Center - position;
            toShip.y = 0f;
            NetworkIdentity watcher = Object.Instantiate(_watcherConfiguration.Prefab, ship.transform);
            watcher.transform.SetLocalPositionAndRotation(position, Quaternion.LookRotation(toShip.normalized, Vector3.up));
            NetworkServer.Spawn(watcher.gameObject);
        }
    }
}
