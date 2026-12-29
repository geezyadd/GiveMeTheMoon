using Features.DiveModule;
using Features.GrabModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.ShopModule.Scripts.Network {
    // The machine by the shop that takes all of a player's crystals at one press of the interact button; they need not
    // stay on it. Any number of players can use it at once. With an empty pocket there is nothing to use.
    public sealed class CrystalReceiver : InteractableBase {
        [SerializeField] private CrystalTrader _trader;

        public override bool CanUse(NetworkIdentity user, GrabController grab) =>
            user.TryGetComponent(out PlayerCrystals crystals) && crystals.Worth > 0
            && user.TryGetComponent(out ShopCustomer customer) && customer.IsAlive;

        public override void ServerUse(NetworkIdentity user, GrabController grab) =>
            _trader.ServerBeginSale(user);
    }
}
