using System;
using Features.HandWeaponModule.Scripts;
using Features.ShipModule.Scripts;
using UnityEngine;

namespace Features.ShopModule.Scripts.Configurations {
    // One tab of the shop window: its title and what it lists. A catalog entry goes to the first tab of the catalog
    // that takes it: modules by their slot type, the repair tools, a hand weapon named in a tab's own list or else all
    // hand weapons, the backpack's levels, the crew's upgrades; a crew tab shows the buy-back of dead crewmates, a sale tab the modules
    // installed on the ship, a tree tab its ShopTreeDefinition. A new tab is a new asset in ShopCatalog's tab list, no code.
    [CreateAssetMenu(fileName = "ShopTab", menuName = "Configurations/ShopModule/" + nameof(ShopTabDefinition))]
    public sealed class ShopTabDefinition : ScriptableObject {
        [SerializeField] private string _title;
        [SerializeField] private ShipModuleType[] _moduleSlotTypes = Array.Empty<ShipModuleType>();
        [SerializeField] private bool _includesRepairTools;
        [Tooltip("Lists every hand weapon no tab names in its own list.")]
        [SerializeField] private bool _includesHandWeapons;
        [Tooltip("Hand weapons this tab lists by name (the hammer and the drill in a tools tab), before any tab that "
            + "lists all hand weapons.")]
        [SerializeField] private HandWeaponDefinition[] _handWeapons = Array.Empty<HandWeaponDefinition>();
        [Tooltip("Lists the backpack's levels.")]
        [SerializeField] private bool _includesBackpacks;
        [Tooltip("Lists the crew's upgrades.")]
        [SerializeField] private bool _includesUpgrades;
        [Tooltip("A tree of hand weapons and upgrade levels shown instead of a list; what it sells is in no other tab.")]
        [SerializeField] private ShopTreeDefinition _tree;
        [Tooltip("Shows the buy-back of dead crewmates.")]
        [SerializeField] private bool _showsCrew;
        [Tooltip("Lists the modules installed on the ship for sale.")]
        [SerializeField] private bool _showsSale;

        public string Title => _title;
        public bool IncludesRepairTools => _includesRepairTools;
        public bool IncludesHandWeapons => _includesHandWeapons;
        public bool IncludesBackpacks => _includesBackpacks;
        public bool IncludesUpgrades => _includesUpgrades;
        public ShopTreeDefinition Tree => _tree;
        public bool ShowsCrew => _showsCrew;
        public bool ShowsSale => _showsSale;

        public bool IncludesModule(ShipModuleType slotType) =>
            Array.IndexOf(_moduleSlotTypes, slotType) >= 0;

        public bool NamesHandWeapon(HandWeaponDefinition handWeapon) =>
            Array.IndexOf(_handWeapons, handWeapon) >= 0 || (_tree != null && _tree.SellsHandWeapon(handWeapon));
    }
}
