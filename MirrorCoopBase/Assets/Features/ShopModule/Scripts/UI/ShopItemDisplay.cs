using UnityEngine;

namespace Features.ShopModule.Scripts.UI {
    public readonly struct ShopItemDisplay {
        public string Name { get; }
        public string ModuleType { get; }
        public string Stats { get; }
        public string Description { get; }
        public string Price { get; }
        public Sprite Icon { get; }
        // The shop tab the item is listed in (ShopCatalog.Tabs), -1 for none.
        public int TabIndex { get; }
        // A tab lists its items from the cheapest up, so the tiers read as a progression.
        public long PriceValue { get; }

        public ShopItemDisplay(string name, string moduleType, string stats, string description, string price, Sprite icon, int tabIndex,
                               long priceValue = 0) {
            Name = name;
            ModuleType = moduleType;
            Stats = stats;
            Description = description;
            Price = price;
            Icon = icon;
            TabIndex = tabIndex;
            PriceValue = priceValue;
        }
    }
}
