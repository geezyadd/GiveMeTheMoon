using System;
using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Network;
using Features.GrabModule.Scripts;
using Features.PoiChallengeModule;
using Mirror;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Features.ContractModule.Scripts.Server {
    // Server: spawns a point's platform below its place on the flight plane, turned at random, and the objects on it,
    // all through the container (the platform's overboard area registers, a trap or a hint gets its services) and with
    // the pose in the spawn message (a prefab with its own ZenAutoInjecter, whose copies on the clients need their
    // services too, injects itself on every peer instead); takes them all down with the field. An object that went away by itself (a mine
    // that went off, a hint picked up) is skipped.
    public sealed class ContractPoiPlatforms : IContractPoiPlatforms {
        private const float FULL_TURN_DEGREES = 360f;

        private readonly IInstantiator _instantiator;
        private readonly List<GameObject> _objects = new();

        public ContractPoiPlatforms(IInstantiator instantiator) =>
            _instantiator = instantiator;

        public ContractPoiPlatform ServerSpawnPlatform(PoiVariantDefinition variant, Vector3 point) {
            if (variant.PlatformPrefab == null) {
                Debug.LogError($"[Contract] POI variant '{variant.Id}' has no platform prefab.");
                return null;
            }

            Vector3 position = point + Vector3.up * variant.PlatformHeightOffset;
            Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, FULL_TURN_DEGREES), 0f);
            GameObject instance = Spawn(variant.PlatformPrefab, new Pose(position, rotation), null);
            return instance.GetComponent<ContractPoiPlatform>();
        }

        public GameObject ServerSpawnObject(GameObject prefab, Pose pose, Action<GameObject> prepare) =>
            Spawn(prefab, pose, prepare);

        public bool TryGetRewardGate(ContractPoiPlatform platform, out IPoiRewardGate gate) {
            gate = platform.RewardGate;
            return gate != null;
        }

        public void ServerDespawnAll() {
            foreach (GameObject spawned in _objects) {
                if (spawned != null && NetworkServer.active)
                    NetworkServer.Destroy(spawned);
            }

            _objects.Clear();
        }

        // A carried item (a hint) is left out: the ship's world shift moves every grabbable item already.
        public void ServerShift(Vector3 delta) {
            foreach (GameObject spawned in _objects) {
                if (spawned != null && spawned.TryGetComponent(out Grabbable _) == false)
                    spawned.transform.position += delta;
            }
        }

        private GameObject Spawn(GameObject prefab, Pose pose, Action<GameObject> prepare) {
            GameObject instance = prefab.TryGetComponent(out ZenAutoInjecter _)
                ? Object.Instantiate(prefab, pose.position, pose.rotation)
                : _instantiator.InstantiatePrefab(prefab, pose.position, pose.rotation, null);
            prepare?.Invoke(instance);
            NetworkServer.Spawn(instance);
            _objects.Add(instance);
            return instance;
        }
    }
}
