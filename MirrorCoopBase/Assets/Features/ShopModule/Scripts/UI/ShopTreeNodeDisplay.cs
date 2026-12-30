using Features.ShopModule.Scripts.Core;
using UnityEngine;

namespace Features.ShopModule.Scripts.UI {
    public readonly struct ShopTreeNodeDisplay {
        public string Name { get; }
        public Sprite Icon { get; }
        public Color Accent { get; }
        // Dots on the tile: which level of an upgrade it is, 0 for a tool.
        public int Pips { get; }
        // Empty once there is nothing left to pay for.
        public string Price { get; }
        public string Stats { get; }
        public string Description { get; }
        public ShopTreeNodeState State { get; }
        public bool IsAffordable { get; }
        // A click buys it: open and paid for, or a bought hand weapon taken once more.
        public bool IsBuyable { get; }
        // A new tier opened it and this player has not looked at it yet: it blinks.
        public bool IsNew { get; }

        public ShopTreeNodeDisplay(string name, Sprite icon, Color accent, int pips, string price, string stats,
            string description, ShopTreeNodeState state, bool isAffordable, bool isBuyable, bool isNew) {
            Name = name;
            Icon = icon;
            Accent = accent;
            Pips = pips;
            Price = price;
            Stats = stats;
            Description = description;
            State = state;
            IsAffordable = isAffordable;
            IsBuyable = isBuyable;
            IsNew = isNew;
        }
    }
}
