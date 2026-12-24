using System.Collections.Generic;
using Features.HandWeaponModule.Scripts;
using Features.ShopModule.Scripts.Core;

namespace Features.AbilityModule {
    // Which ability sits in which slot: the bought ones, each in the slot its definition names. One that a later purchase
    // took the place of is gone from its slot.
    public static class AbilitySlots {
        public const int COUNT = 3;
        public const int NONE = -1;

        // The index in the shop's hand weapons of the ability in this slot, NONE for an empty one.
        public static int Find(IReadOnlyList<HandWeaponDefinition> handWeapons, int bought, int slot) {
            for (int i = 0; i < handWeapons.Count; i++)
                if (handWeapons[i].IsAbility && handWeapons[i].AbilitySlot == slot && IsOwned(handWeapons, bought, i))
                    return i;

            return NONE;
        }

        public static bool IsOwned(IReadOnlyList<HandWeaponDefinition> handWeapons, int bought, int index) =>
            index >= 0 && index < handWeapons.Count && handWeapons[index].IsAbility
            && ShopHandWeaponsBought.Contains(bought, index)
            && ShopToolRule.IsReplaced(handWeapons, bought, handWeapons[index]) == false;
    }
}
