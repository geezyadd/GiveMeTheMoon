using System.Collections.Generic;
using Features.PoiChallengeModule;
using Features.ShipModule.Scripts.Overboard;
using UnityEngine;

namespace Features.ContractModule.Scripts.Network {
    // The root of a point of interest's platform (a Mirror prefab named by a PoiVariantDefinition, with a
    // ContractPoiObject): the ground the crew lands on and the slots its traps and hints stand in. The server spawns it
    // through the container, so its overboard area registers and the platform is safe ground in flight. A point with a
    // challenge keeps its card under a reward gate (the dome): the card is laid out only once the gate opens.
    public sealed class ContractPoiPlatform : MonoBehaviour {
        [SerializeField] private OverboardArea _area;
        [SerializeField] private List<PoiSlot> _slots = new();
        [Tooltip("The point's reward gate (an IPoiRewardGate, the dome); empty: the card lies out at once.")]
        [SerializeField] private MonoBehaviour _rewardGate;

        public OverboardArea Area => _area;
        public IReadOnlyList<PoiSlot> Slots => _slots;

        public bool HasRewardGate =>
            _rewardGate != null;

        // Null when the gate field holds something that is not a gate (the data check fails on it).
        public IPoiRewardGate RewardGate =>
            _rewardGate as IPoiRewardGate;
    }
}
