using System.Collections.Generic;
using Features.HandWeaponModule.Scripts;
using Features.PirateModule.Body;
using Features.PirateModule.Brain;
using Features.PirateModule.Configuration;
using Features.PirateModule.Island;
using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Features.PirateModule.Core {
    // Spawns the pirates of every pirate island on the server. A pirate is put into the island's scene, so it goes away with the lobby;
    // nobody owns it, so the server simulates its body and every client shows a copy (PlayerReplicaModule). Its
    // components are injected on every peer by the prefab's ZenAutoInjecter, the way a player's are. Each pirate gets a random hand weapon of the
    // configuration (PirateWeaponHand). A pirate that
    // replaces a dead one appears where no pirate stands and no player looks.
    public sealed class PirateSpawnService : IPirateSpawnService {
        // A walk point with a living pirate this close is taken, meters.
        private const float TAKEN_RADIUS = 1.5f;
        // Where a player would look at a pirate standing at the point: its chest, above the point.
        private const float CHEST_HEIGHT = 1.2f;

        private readonly PirateConfiguration _pirateConfiguration;
        private readonly IPirateSpawnPointRule _pirateSpawnPointRule;
        private readonly PirateSenses _senses;
        private readonly System.Random _random = new();
        private readonly List<bool> _usable = new();
        private readonly List<Vector3> _pirates = new();
        private readonly List<SpawnedPirate> _spawned = new();

        public PirateSpawnService(PirateConfiguration pirateConfiguration, IPirateSpawnPointRule pirateSpawnPointRule,
            PirateSenses senses) {
            _pirateConfiguration = pirateConfiguration;
            _pirateSpawnPointRule = pirateSpawnPointRule;
            _senses = senses;
        }

        public void ServerSpawnOn(PirateIsland island) {
            IReadOnlyList<PirateWalkPoint> points = island.WalkPoints;
            IReadOnlyList<int> picked = _pirateSpawnPointRule.PickDistinct(_pirateConfiguration.Count, points.Count, _random);
            for (int i = 0; i < picked.Count; i++)
                Spawn(island, points[picked[i]]);
        }

        public bool ServerTrySpawnUnseen(PirateIsland island) {
            CollectLivingPirates();
            IReadOnlyList<PirateWalkPoint> points = island.WalkPoints;
            _usable.Clear();
            for (int i = 0; i < points.Count; i++)
                _usable.Add(points[i] != null && IsFree(points[i].Position)
                    && _senses.CanAnyPlayerSee(points[i].Position + Vector3.up * CHEST_HEIGHT) == false);

            int pick = _pirateSpawnPointRule.PickUsable(_usable, _random);
            if (pick < 0)
                return false;

            Spawn(island, points[pick]);
            return true;
        }

        public void ServerRemoveWithoutIsland() {
            for (int i = _spawned.Count - 1; i >= 0; i--) {
                SpawnedPirate spawned = _spawned[i];
                if (spawned.Pirate != null && spawned.Island != null && spawned.Island.IsAwake)
                    continue;

                _spawned.RemoveAt(i);
                if (spawned.Pirate == null)
                    continue;

                if (spawned.Pirate.TryGetComponent(out PirateWeaponHand hand))
                    hand.ServerDestroyWeapon();
                NetworkServer.Destroy(spawned.Pirate);
            }
        }

        private void Spawn(PirateIsland island, PirateWalkPoint point) {
            NetworkIdentity pirate = Object.Instantiate(_pirateConfiguration.Prefab, point.Position, point.Rotation);
            // Before the spawn: the brain is built in OnStartServer with the island's walk points, and the death needs
            // the island to have the pirate replaced.
            if (pirate.TryGetComponent(out PirateTreeRunner treeRunner))
                treeRunner.ServerSetIsland(island);
            if (pirate.TryGetComponent(out PirateDeath death))
                death.ServerSetIsland(island);
            SceneManager.MoveGameObjectToScene(pirate.gameObject, island.gameObject.scene);
            NetworkServer.Spawn(pirate.gameObject);
            _spawned.Add(new SpawnedPirate(island, pirate.gameObject));
            if (island.HasWeapons)
                GiveWeapon(pirate, island);
        }

        // One of the configured hand weapons at random: its own item, spawned in the island's scene and put in the hand.
        private void GiveWeapon(NetworkIdentity pirate, PirateIsland island) {
            IReadOnlyList<HandWeaponDefinition> weapons = _pirateConfiguration.Weapons;
            if (weapons.Count == 0 || pirate.TryGetComponent(out PirateWeaponHand hand) == false)
                return;

            HandWeaponDefinition weapon = weapons[_random.Next(weapons.Count)];
            if (weapon == null || weapon.ItemPrefab == null)
                return;

            HandWeaponItem item = Object.Instantiate(weapon.ItemPrefab, hand.MuzzlePosition, pirate.transform.rotation);
            SceneManager.MoveGameObjectToScene(item.gameObject, island.gameObject.scene);
            NetworkServer.Spawn(item.gameObject);
            hand.ServerGive(item.GetComponent<NetworkIdentity>());
        }

        private void CollectLivingPirates() {
            _pirates.Clear();
            foreach (NetworkIdentity identity in NetworkServer.spawned.Values)
                if (identity != null && identity.TryGetComponent(out PirateHealth health) && health.IsAlive)
                    _pirates.Add(health.Center);
        }

        private bool IsFree(Vector3 point) {
            for (int i = 0; i < _pirates.Count; i++) {
                Vector3 flat = _pirates[i] - point;
                flat.y = 0f;
                if (flat.sqrMagnitude < TAKEN_RADIUS * TAKEN_RADIUS)
                    return false;
            }

            return true;
        }

        private readonly struct SpawnedPirate {
            public readonly PirateIsland Island;
            public readonly GameObject Pirate;

            public SpawnedPirate(PirateIsland island, GameObject pirate) {
                Island = island;
                Pirate = pirate;
            }
        }
    }
}
