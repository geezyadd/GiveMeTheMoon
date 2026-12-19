using Features.GrabModule.Scripts;
using UnityEngine;

namespace Features.ShopModule.Scripts.Core {
    public interface IShopItemSpawnService {
        public void SpawnAtDelivery(Grabbable itemPrefab, Transform deliveryPoint);
        // The trader throws the item out of the window (its forward is the way out) at the buyer's feet. Gives the
        // thrown body.
        public Rigidbody ThrowToBuyer(Grabbable itemPrefab, Transform window, Vector3 buyer);
    }
}
