using System;
using Features.ShipModule.Scripts;
using UnityEngine;

namespace Features.ShopModule.Scripts.Configurations {
    // One tab of the shop window: its title and what it lists. A catalog entry goes to the first tab of the catalog
    // that takes it: modules by their slot type, the repair tools, the hand weapons; a crew tab shows the buy-back of
    // dead crewmates, a sale tab the modules installed on the ship. A new tab is a new asset in ShopCatalog's tab list, no code.
    [CreateAssetMenu(fileName = "ShopTab", menuName = "Configurations/ShopModule/" + nameof(ShopTabDefinition))]
    public sealed class ShopTabDefinition : ScriptableObject {
        [SerializeField] private string _title;
        [SerializeField] private ShipModuleType[] _moduleSlotTypes = Array.Empty<ShipModuleType>();
        [SerializeField] private bool _includesRepairTools;
        [SerializeField] private bool _includesHandWeapons;
        [Tooltip("Shows the buy-back of dead crewmates.")]
        [SerializeField] private bool _showsCrew;
        [Tooltip("Lists the modules installed on the ship for sale.")]
        [SerializeField] private bool _showsSale;

        public string Title => _title;
        public bool IncludesRepairTools => _includesRepairTools;
        public bool IncludesHandWeapons => _includesHandWeapons;
        public bool ShowsCrew => _showsCrew;
        public bool ShowsSale => _showsSale;

        public bool IncludesModule(ShipModuleType slotType) =>
            Array.IndexOf(_moduleSlotTypes, slotType) >= 0;
    }
}
