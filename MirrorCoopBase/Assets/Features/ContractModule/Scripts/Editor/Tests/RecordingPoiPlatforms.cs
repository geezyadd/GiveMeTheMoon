using System;
using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Network;
using Features.ContractModule.Scripts.Server;
using Features.PoiChallengeModule;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Features.ContractModule.Editor.Tests {
    // Records what the server would spawn for the points instead of spawning Mirror objects: the platforms' points and
    // the objects' prefabs. A platform is a bare object with the given slots, so the content can be filled on it.
    public sealed class RecordingPoiPlatforms : IContractPoiPlatforms {
        private readonly List<Vector3> _spawned = new();
        private readonly List<GameObject> _objects = new();
        private readonly List<GameObject> _created = new();

        public IReadOnlyList<Vector3> Spawned => _spawned;
        public IReadOnlyList<GameObject> Objects => _objects;
        public int DespawnCount { get; private set; }
        // The last object spawned on a platform; null: none yet.
        public GameObject LastCreated { get; private set; }
        // The platform a spawn hands out; null: none.
        public ContractPoiPlatform Platform { get; set; }
        // The gate a platform keeps its card under; null: none.
        public IPoiRewardGate Gate { get; set; }
        // Called with each object as it is spawned, after its preparation; null: nothing.
        public Action<GameObject> OnSpawned { get; set; }

        public ContractPoiPlatform ServerSpawnPlatform(PoiVariantDefinition variant, Vector3 point) {
            _spawned.Add(point);
            return Platform;
        }

        public GameObject ServerSpawnObject(GameObject prefab, Pose pose, Action<GameObject> prepare) {
            GameObject instance = Object.Instantiate(prefab, pose.position, pose.rotation);
            _created.Add(instance);
            LastCreated = instance;
            prepare?.Invoke(instance);
            _objects.Add(prefab);
            OnSpawned?.Invoke(instance);
            return instance;
        }

        public bool TryGetRewardGate(ContractPoiPlatform platform, out IPoiRewardGate gate) {
            gate = Gate;
            return gate != null;
        }

        public void ServerDespawnAll() {
            _spawned.Clear();
            _objects.Clear();
            DespawnCount++;
        }

        public void ServerShift(Vector3 delta) {
            for (int i = 0; i < _spawned.Count; i++)
                _spawned[i] += delta;
        }

        public void DestroyCreated() {
            foreach (GameObject created in _created)
                Object.DestroyImmediate(created);

            _created.Clear();
        }
    }
}
