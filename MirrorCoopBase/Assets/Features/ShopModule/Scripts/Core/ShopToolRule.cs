using System.Collections.Generic;
using Features.GrabModule.Scripts;
using Features.HandWeaponModule.Scripts;

namespace Features.ShopModule.Scripts.Core {
    // When a player may buy a tool: a paid one not while they carry it, a new one would only take the old one's place. A
    // free one (the drill) can always be taken anew. Lost, thrown away or handed to a crewmate it can be bought again.
    public static class ShopToolRule {
        public static bool CanBuy(long price, bool isCarried) =>
            price <= 0 || isCarried == false;

        public static bool IsCarried(IReadOnlyList<Grabbable> carried, HandWeaponDefinition tool) {
            foreach (Grabbable item in carried)
                if (item != null && item.TryGetComponent(out HandWeaponItem weapon) && weapon.HandDefinition == tool)
                    return true;

            return false;
        }
    }
}
