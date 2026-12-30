using System.Collections.Generic;
using Features.GrabModule.Scripts;
using Features.HandWeaponModule.Scripts;

namespace Features.ShopModule.Scripts.Core {
    // When a player may buy a tool: a paid one not while they carry it, a new one would only take the old one's place. A
    // free one (the drill) can always be taken anew. Lost, thrown away or handed to a crewmate it can be bought again.
    public static class ShopToolRule {
        public static bool CanBuy(long price, bool isCarried) =>
            price <= 0 || isCarried == false;

        // One of the hand weapons this player has bought took its place. handWeapons: the shop's list, bought: a bit each.
        public static bool IsReplaced(IReadOnlyList<HandWeaponDefinition> handWeapons, int bought, HandWeaponDefinition tool) {
            for (int i = 0; i < handWeapons.Count; i++) {
                if (ShopHandWeaponsBought.Contains(bought, i) == false)
                    continue;

                foreach (HandWeaponDefinition replaced in handWeapons[i].Replaces)
                    if (replaced != null && replaced.Id == tool.Id)
                        return true;
            }

            return false;
        }

        // An ability is not carried: once bought it is the player's for the whole run.
        public static bool IsBoughtAbility(IReadOnlyList<HandWeaponDefinition> handWeapons, int bought, HandWeaponDefinition tool) {
            for (int i = 0; i < handWeapons.Count; i++)
                if (handWeapons[i].Id == tool.Id)
                    return tool.IsAbility && ShopHandWeaponsBought.Contains(bought, i);

            return false;
        }

        public static bool IsCarried(IReadOnlyList<Grabbable> carried, HandWeaponDefinition tool) {
            foreach (Grabbable item in carried)
                if (item != null && item.TryGetComponent(out HandWeaponItem weapon) && weapon.HandDefinition == tool)
                    return true;

            return false;
        }
    }
}
