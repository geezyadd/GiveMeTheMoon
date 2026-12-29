using Features.DiveModule;
using Features.GrabModule.Scripts;
using Features.GrabModule.Scripts.Held;
using Mirror;
using UnityEngine;

namespace Features.ShopModule.Scripts.Network {
    // The machine by the shop that takes a player's crystals for as long as they hold the interact button on it. Any number
    // of players can hold it at once. With an empty pocket there is nothing to use.
    public sealed class CrystalReceiver : InteractableBase, IHeldUse {
        [SerializeField] private CrystalTrader _trader;

        public override bool CanUse(NetworkIdentity user, GrabController grab) =>
            user.TryGetComponent(out PlayerCrystals crystals) && crystals.Worth > 0
            && user.TryGetComponent(out ShopCustomer customer) && customer.IsAlive;

        public bool ServerTryTakeHold(NetworkIdentity user) {
            _trader.ServerBeginSale(user);
            return true;
        }

        public void ServerLetGo(NetworkIdentity user) =>
            _trader.ServerEndSale(user);
    }
}
