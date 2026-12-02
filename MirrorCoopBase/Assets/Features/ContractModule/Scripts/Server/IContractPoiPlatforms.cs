using System;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Network;
using Features.PoiChallengeModule;
using UnityEngine;

namespace Features.ContractModule.Scripts.Server {
    // Server: the Mirror objects of the active contract's points standing in the field now (platforms and what stands
    // on them).
    public interface IContractPoiPlatforms {
        // The point's platform below its place on the flight plane; null when the variant has no platform.
        public ContractPoiPlatform ServerSpawnPlatform(PoiVariantDefinition variant, Vector3 point);
        // An object on a platform at the pose; prepare runs on the new instance before it is spawned.
        public GameObject ServerSpawnObject(GameObject prefab, Pose pose, Action<GameObject> prepare);
        // The gate (the dome of a challenge) the platform keeps its card under; false: the card lies out at once.
        public bool TryGetRewardGate(ContractPoiPlatform platform, out IPoiRewardGate gate);
        public void ServerDespawnAll();
        public void ServerShift(Vector3 delta);
    }
}
