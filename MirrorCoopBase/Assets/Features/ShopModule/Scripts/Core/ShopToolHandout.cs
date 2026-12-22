using System.Collections.Generic;
using Features.GrabModule.Scripts;
using Features.HandWeaponModule.Scripts;
using Features.NetworkModelModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.ShopModule.Scripts.Core {
    // A bought tool goes straight into the buyer's inventory, or lies at their feet when it is full. A player has one of
    // each tool: the one they took before dissolves wherever it is, unless another player carries it now.
    public sealed class ShopToolHandout : IShopToolHandout {
        private readonly IPlayerIdentityService _playerIdentityService;
        private readonly Dictionary<(PlayerKey Player, string ToolId), Grabbable> _given = new();
        private readonly List<Grabbable> _carried = new();

        public ShopToolHandout(IPlayerIdentityService playerIdentityService) =>
            _playerIdentityService = playerIdentityService;

        public bool ServerCanGive(HandWeaponDefinition tool, IShopBuyer buyer) {
            buyer.Identity.GetComponent<GrabController>().CollectItems(_carried);
            return ShopToolRule.CanBuy(tool.Price, ShopToolRule.IsCarried(_carried, tool));
        }

        public void ServerGive(HandWeaponDefinition tool, IShopBuyer buyer) {
            GrabController hand = buyer.Identity.GetComponent<GrabController>();
            (PlayerKey Player, string ToolId) slot = (_playerIdentityService.GetKey(buyer.Identity.connectionToClient), tool.Id);
            if (_given.TryGetValue(slot, out Grabbable old) && old != null)
                DissolveOld(old, hand);

            GameObject instance = Object.Instantiate(tool.ItemPrefab.gameObject, buyer.Position, Quaternion.identity);
            NetworkServer.Spawn(instance);
            Grabbable item = instance.GetComponent<Grabbable>();
            _given[slot] = item;
            hand.ServerGive(item);
        }

        private void DissolveOld(Grabbable old, GrabController hand) {
            hand.CollectItems(_carried);
            if (_carried.Contains(old))
                hand.ServerLetGo(old);
            else if (old.CanBeGrabbed == false)
                return;

            old.GetComponent<DissolvingItem>().ServerDissolve();
        }
    }
}
