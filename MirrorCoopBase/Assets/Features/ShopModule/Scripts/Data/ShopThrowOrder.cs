using Features.GrabModule.Scripts;
using Features.ShopModule.Scripts.Core;
using Mirror;
using UnityEngine;

namespace Features.ShopModule.Scripts.Data {
    // A bought item the trader still has to throw, out of which window and to whom.
    public readonly struct ShopThrowOrder {
        private readonly NetworkIdentity _buyer;
        private readonly Vector3 _boughtAt;

        public ShopThrowOrder(Grabbable itemPrefab, Transform window, NetworkIdentity buyer, Vector3 boughtAt) {
            ItemPrefab = itemPrefab;
            Window = window;
            _buyer = buyer;
            _boughtAt = boughtAt;
        }

        public Grabbable ItemPrefab { get; }
        // Null once the kiosk is gone.
        public Transform Window { get; }

        // Null when the buyer left the game.
        public IShopThrowCatcher Catcher => _buyer != null ? _buyer.GetComponent<IShopThrowCatcher>() : null;

        // A buyer who left the game meanwhile: where they stood as they bought it.
        public Vector3 BuyerPosition => _buyer != null ? _buyer.transform.position : _boughtAt;
    }
}
