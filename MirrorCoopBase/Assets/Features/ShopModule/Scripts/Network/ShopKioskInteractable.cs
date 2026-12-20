using Features.GrabModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.ShopModule.Scripts.Network {
    // The station's shop counter. It is part of the landing pad, so it appears, moves and disappears with the pad;
    // the player's ShopCustomer decides whether this player may open the shop. A kiosk that works in flight (the
    // trader's) skips the station-only check; alive and distance still apply. What is in the hand does not matter.
    public sealed class ShopKioskInteractable : InteractableBase {
        private const string MISSING_CUSTOMER_ERROR = "{0} has no " + nameof(ShopCustomer) + ".";

        [Tooltip("Where bought items appear; not used with a throw window.")]
        [SerializeField] private Transform _deliveryPoint;
        [Tooltip("Set: the trader throws bought items out of here to the buyer; its forward is the way out.")]
        [SerializeField] private Transform _throwWindow;
        [Tooltip("Open in any phase, not only while the ship stands at a station (the trader's kiosk).")]
        [SerializeField] private bool _worksInFlight;

        private NetworkIdentity _lastUser;
        private ShopCustomer _lastCustomer;

        public Transform DeliveryPoint =>
            _deliveryPoint;

        public Transform ThrowWindow =>
            _throwWindow;

        public bool WorksInFlight =>
            _worksInFlight;

        public override bool CanUse(NetworkIdentity user, GrabController grab) =>
            FindCustomer(user).CanOpenShopAt(this);

        public override void ServerUse(NetworkIdentity user, GrabController grab) =>
            FindCustomer(user).ServerOpenShop(this);

        // The aim asks every frame while the kiosk is under the crosshair: the lookup runs once per user.
        private ShopCustomer FindCustomer(NetworkIdentity user) {
            if (user == _lastUser)
                return _lastCustomer;

            if (user.TryGetComponent(out ShopCustomer customer) == false)
                throw new MissingComponentException(string.Format(MISSING_CUSTOMER_ERROR, user.name));

            _lastUser = user;
            _lastCustomer = customer;
            return customer;
        }
    }
}
