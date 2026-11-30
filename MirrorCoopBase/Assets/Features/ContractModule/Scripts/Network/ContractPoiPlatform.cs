using System.Collections.Generic;
using Features.ShipModule.Scripts.Overboard;
using UnityEngine;

namespace Features.ContractModule.Scripts.Network {
    // The root of a point of interest's platform (a Mirror prefab named by a PoiVariantDefinition, with a
    // ContractPoiObject): the ground the crew lands on and the slots its traps and hints stand in. The server spawns it
    // through the container, so its overboard area registers and the platform is safe ground in flight.
    public sealed class ContractPoiPlatform : MonoBehaviour {
        [SerializeField] private OverboardArea _area;
        [SerializeField] private List<PoiSlot> _slots = new();

        public OverboardArea Area => _area;
        public IReadOnlyList<PoiSlot> Slots => _slots;
    }
}
