using UnityEngine;

namespace Features.ShopModule.Scripts.UI {
    // One row of the sale tab: a module installed on the ship, ready to show.
    public readonly struct ShopSaleDisplay {
        public string SocketId { get; }
        public ShopItemDisplay Item { get; }

        public ShopSaleDisplay(string socketId, string name, string moduleType, string priceNote, string warning, string price, Sprite icon) {
            SocketId = socketId;
            Item = new ShopItemDisplay(name, moduleType, priceNote, warning, price, icon, -1);
        }
    }
}
