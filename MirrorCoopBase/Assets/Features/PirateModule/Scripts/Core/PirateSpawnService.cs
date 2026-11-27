using System.Collections.Generic;
using Features.PirateModule.Brain;
using Features.PirateModule.Configuration;
using Features.PirateModule.Island;
using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Features.PirateModule.Core {
    // Spawns the lobby pirates on the server. A pirate is put into the island's scene, so it goes away with the lobby;
    // nobody owns it, so the server simulates its body and every client shows a copy (PlayerReplicaModule). Its
    // components are injected on every peer by the prefab's ZenAutoInjecter, the way a player's are.
    public sealed class PirateSpawnService : IPirateSpawnService {
        private readonly PirateConfiguration _pirateConfiguration;
        private readonly IPirateSpawnPointRule _pirateSpawnPointRule;
        private readonly System.Random _random = new();

        public PirateSpawnService(PirateConfiguration pirateConfiguration, IPirateSpawnPointRule pirateSpawnPointRule) {
            _pirateConfiguration = pirateConfiguration;
            _pirateSpawnPointRule = pirateSpawnPointRule;
        }

        public void ServerSpawnOn(PirateIsland island) {
            IReadOnlyList<PirateWalkPoint> points = island.WalkPoints;
            IReadOnlyList<int> picked = _pirateSpawnPointRule.PickDistinct(_pirateConfiguration.Count, points.Count, _random);
            for (int i = 0; i < picked.Count; i++)
                Spawn(island, points[picked[i]], island.gameObject.scene);
        }

        private void Spawn(PirateIsland island, PirateWalkPoint point, Scene scene) {
            NetworkIdentity pirate = Object.Instantiate(_pirateConfiguration.Prefab, point.Position, point.Rotation);
            // Before the spawn: the brain is built in OnStartServer with the island's walk points.
            if (pirate.TryGetComponent(out PirateTreeRunner treeRunner))
                treeRunner.ServerSetIsland(island);
            SceneManager.MoveGameObjectToScene(pirate.gameObject, scene);
            NetworkServer.Spawn(pirate.gameObject);
        }
    }
}
