using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Core {
    // One filled slot of a point's platform: the slot's index in the platform's list and what stands in it.
    public readonly struct PoiSlotFill {
        public int SlotIndex { get; }
        public PoiEntityDefinition Entity { get; }

        public PoiSlotFill(int slotIndex, PoiEntityDefinition entity) {
            SlotIndex = slotIndex;
            Entity = entity;
        }
    }
}
