using System.Collections.Generic;

namespace Features.ShopModule.Scripts.Core {
    public sealed class ShopModuleSlotRule : IShopModuleSlotRule {
        private const int NONE = -1;

        public int Pick(IReadOnlyList<ShopModuleSlot> slots, string moduleId) {
            if (slots == null)
                return NONE;

            for (int i = 0; i < slots.Count; i++) {
                if (slots[i].Occupied == false)
                    return i;
            }

            int picked = NONE;
            for (int i = 0; i < slots.Count; i++) {
                if (slots[i].ModuleId == moduleId)
                    continue;

                if (picked == NONE || slots[i].Price < slots[picked].Price)
                    picked = i;
            }

            return picked;
        }
    }
}
