using System;
using System.Collections.Generic;
using Features.BackpackModule;
using Features.HandWeaponModule.Scripts;
using Features.ShipDamageModule.Scripts.Repair;
using Features.ShipModule.Scripts;
using UnityEngine;

namespace Features.ShopModule.Scripts.Configurations {
    [CreateAssetMenu(
        fileName = nameof(ShopCatalog) + "_Default",
        menuName = "Configurations/ShopModule/" + nameof(ShopCatalog))]
    public sealed class ShopCatalog : ScriptableObject {
        [SerializeField] private ModuleDefinition[] _modules = Array.Empty<ModuleDefinition>();
        [Tooltip("Repair tools, listed in the shop after the modules.")]
        [SerializeField] private RepairToolDefinition[] _tools = Array.Empty<RepairToolDefinition>();
        [Tooltip("Weapons carried in the hand, listed in the shop after the tools.")]
        [SerializeField] private HandWeaponDefinition[] _handWeapons = Array.Empty<HandWeaponDefinition>();
        [Tooltip("On: a hand weapon can be bought only after the crew has bought the one before it in the list.")]
        [SerializeField] private bool _sellsHandWeaponsInOrder;
        [Tooltip("The backpack's levels, listed in the shop after the hand weapons (all but the first, which every player "
            + "starts with).")]
        [SerializeField] private BackpackCatalog _backpacks;
        [Tooltip("The shop window's tabs, in order; every entry is listed in the first tab that takes it.")]
        [SerializeField] private ShopTabDefinition[] _tabs = Array.Empty<ShopTabDefinition>();

        public IReadOnlyList<ModuleDefinition> Modules => _modules;
        public IReadOnlyList<RepairToolDefinition> Tools => _tools;
        public IReadOnlyList<HandWeaponDefinition> HandWeapons => _handWeapons;
        public bool SellsHandWeaponsInOrder => _sellsHandWeaponsInOrder;
        public IReadOnlyList<ShopTabDefinition> Tabs => _tabs;
        public BackpackCatalog Backpacks => _backpacks;
        // Shop entry indices: the modules first, then the tools, then the hand weapons, then the backpack's levels.
        public int EntryCount => BackpackEntryStart + BackpackUpgradeCount;
        public int BackpackEntryStart => _modules.Length + _tools.Length + _handWeapons.Length;
        private int BackpackUpgradeCount => _backpacks != null ? _backpacks.UpgradeCount : 0;

        // The backpack level an entry sells (1 for the first entry after the hand weapons), false for other entries.
        public bool TryGetBackpackTier(int entryIndex, out int tier) {
            tier = entryIndex - BackpackEntryStart + 1;
            return entryIndex >= BackpackEntryStart && entryIndex < EntryCount;
        }

        // The index in HandWeapons of the one an entry sells, false for other entries.
        public bool TryGetHandWeapon(int entryIndex, out int index) {
            index = entryIndex - _modules.Length - _tools.Length;
            return index >= 0 && index < _handWeapons.Length;
        }

        // The index of the first tab that takes the entry, -1 when none does.
        public int TabOfModule(ShipModuleType slotType) {
            for (int i = 0; i < _tabs.Length; i++)
                if (_tabs[i] != null && _tabs[i].IncludesModule(slotType))
                    return i;
            return -1;
        }

        public int TabOfRepairTools() {
            for (int i = 0; i < _tabs.Length; i++)
                if (_tabs[i] != null && _tabs[i].IncludesRepairTools)
                    return i;
            return -1;
        }

        // A tab that names the hand weapon first, else the first tab that lists all hand weapons.
        public int TabOfHandWeapon(HandWeaponDefinition handWeapon) {
            for (int i = 0; i < _tabs.Length; i++)
                if (_tabs[i] != null && _tabs[i].NamesHandWeapon(handWeapon))
                    return i;
            return TabOfHandWeapons();
        }

        public int TabOfBackpacks() {
            for (int i = 0; i < _tabs.Length; i++)
                if (_tabs[i] != null && _tabs[i].IncludesBackpacks)
                    return i;
            return -1;
        }

        public int TabOfHandWeapons() {
            for (int i = 0; i < _tabs.Length; i++)
                if (_tabs[i] != null && _tabs[i].IncludesHandWeapons)
                    return i;
            return -1;
        }
    }
}
