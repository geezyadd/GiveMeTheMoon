using System;

namespace Features.ShopModule.Scripts.Core {
    // How far the shop's stock is open: the level the crew's experience has reached in a dive.
    public interface IShopStock {
        // Shop nodes of a higher tier are hidden.
        public int OpenTier { get; }

        // How many blueprints the crew has found: nodes that wait for a later one are hidden.
        public int Blueprints { get; }

        // Nodes of a tier past this one were opened during the run: they are new until a player looks at them.
        public int StartTier { get; }

        public event Action OnChanged;
    }
}
