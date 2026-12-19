using Features.ShopModule.Scripts.Configurations;
using Features.ShopModule.Scripts.Core;
using Features.ShopModule.Scripts.Data;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.ShopModule.Scripts.Systems {
    public sealed class ShopThrowSystem : IShopThrowSystem, ITickable {
        private readonly ShopThrowQueue<ShopThrowOrder> _queue = new();
        private readonly IShopItemSpawnService _shopItemSpawnService;
        private readonly IShopHeadThrowSystem _shopHeadThrowSystem;
        private readonly ShopKioskConfiguration _shopKioskConfiguration;

        public ShopThrowSystem(IShopItemSpawnService shopItemSpawnService, IShopHeadThrowSystem shopHeadThrowSystem,
                               ShopKioskConfiguration shopKioskConfiguration) {
            _shopItemSpawnService = shopItemSpawnService;
            _shopHeadThrowSystem = shopHeadThrowSystem;
            _shopKioskConfiguration = shopKioskConfiguration;
        }

        public void Tick() {
            if (NetworkServer.active == false) {
                _queue.Clear();
                return;
            }

            if (_queue.TryTake(Time.time, _shopKioskConfiguration.ThrowGapSeconds, out ShopThrowOrder order) == false ||
                order.Window == null)
                return;

            Rigidbody item = _shopItemSpawnService.ThrowToBuyer(order.ItemPrefab, order.Window, order.BuyerPosition);
            _shopHeadThrowSystem.TrySteer(item, order.Catcher);
        }

        public void Add(uint buyerNetId, ShopThrowOrder order) =>
            _queue.Add(buyerNetId, order);

        public void OpenShop(uint buyerNetId) =>
            _queue.OpenShop(buyerNetId);

        public void CloseShop(uint buyerNetId) =>
            _queue.CloseShop(buyerNetId, Time.time, _shopKioskConfiguration.ThrowDelaySeconds);
    }
}
