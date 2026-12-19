using UnityEngine;

namespace Features.ShopModule.Scripts.Core {
    // Server: steers a thrown item into the buyer's head, wherever the buyer moves meanwhile.
    public interface IShopHeadThrowSystem {
        // False when the head cannot be hit: the item is left to its own flight.
        public bool TrySteer(Rigidbody item, IShopThrowCatcher catcher);
    }
}
