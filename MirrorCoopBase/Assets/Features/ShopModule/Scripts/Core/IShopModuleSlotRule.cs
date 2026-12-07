using System.Collections.Generic;

namespace Features.ShopModule.Scripts.Core {
    public interface IShopModuleSlotRule {
        // Where a bought module goes: an empty socket first, else the one with the cheapest other module.
        // -1 when every socket already holds this module (or there is none).
        public int Pick(IReadOnlyList<ShopModuleSlot> slots, string moduleId);
    }
}
