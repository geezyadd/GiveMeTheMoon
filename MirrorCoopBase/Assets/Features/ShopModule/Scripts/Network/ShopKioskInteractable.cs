using Features.GrabModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.ShopModule.Scripts.Network {
    // The station's shop counter. It is part of the landing pad, so it appears, moves and disappears with the pad;
    // the player's ShopCustomer decides whether this player may open the shop. A kiosk that works in flight (the
    // trader's) skips the station-only check; alive and distance still apply. What is in the hand does not matter.
    // It serves one player at a time: from opening the shop until they close it, die, leave the game or are too far away
    // (whatever moved them, a shove too), nobody else can open it.
    public sealed class ShopKioskInteractable : InteractableBase {
        private const uint NOBODY = 0;
        private const string MISSING_CUSTOMER_ERROR = "{0} has no " + nameof(ShopCustomer) + ".";

        [Tooltip("Where bought items that are no hand weapon appear; a hand weapon goes into the buyer's inventory.")]
        [SerializeField] private Transform _deliveryPoint;
        [Tooltip("Open in any phase, not only while the ship stands at a station (the trader's kiosk).")]
        [SerializeField] private bool _worksInFlight;

        // Who has the shop open here, by net id; 0: nobody.
        [SyncVar] private uint _occupantNetId;

        private ShopCustomer _occupant;
        private NetworkIdentity _lastUser;
        private ShopCustomer _lastCustomer;

        public Transform DeliveryPoint =>
            _deliveryPoint;

        public bool WorksInFlight =>
            _worksInFlight;

        public bool IsBusyFor(NetworkIdentity user) =>
            _occupantNetId != NOBODY && _occupantNetId != user.netId;

        private void Update() {
            if (isServer && _occupantNetId != NOBODY && (_occupant == null || _occupant.CanStayAt(this) == false))
                ServerFree();
        }

        [Server]
        public void ServerOccupy(ShopCustomer customer) {
            _occupant = customer;
            _occupantNetId = customer.netId;
        }

        [Server]
        public void ServerLeave(ShopCustomer customer) {
            if (_occupant == customer)
                ServerFree();
        }

        private void ServerFree() {
            _occupant = null;
            _occupantNetId = NOBODY;
        }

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
