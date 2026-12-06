using UnityEngine;

namespace Features.ShopModule.Scripts.Data {
    // One module installed on the ship that the shop would buy now, and for how much.
    public readonly struct ShopSaleOffer {
        public string SocketId { get; }
        public string ModuleName { get; }
        public string ModuleType { get; }
        public Sprite Icon { get; }
        public long Price { get; }
        public bool IsBoughtHere { get; }
        // Someone sits at it: selling stands them up.
        public bool HasOccupant { get; }

        public ShopSaleOffer(string socketId, string moduleName, string moduleType, Sprite icon, long price, bool isBoughtHere, bool hasOccupant) {
            SocketId = socketId;
            ModuleName = moduleName;
            ModuleType = moduleType;
            Icon = icon;
            Price = price;
            IsBoughtHere = isBoughtHere;
            HasOccupant = hasOccupant;
        }

        public bool Equals(ShopSaleOffer other) =>
            SocketId == other.SocketId && ModuleName == other.ModuleName && Price == other.Price
            && IsBoughtHere == other.IsBoughtHere && HasOccupant == other.HasOccupant;
    }
}
