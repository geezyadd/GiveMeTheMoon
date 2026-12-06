using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Generated;
using Features.ShopModule.Scripts.Core;
using Features.ShopModule.Scripts.Data;

namespace Features.ShopModule.Scripts.Systems {
    public sealed class ShopPurchaseSystem : IShopPurchaseSystem {
        private readonly IShopPurchaseService _shopPurchaseService;
        private readonly IShopItemSpawnService _shopItemSpawnService;
        private readonly IShopAccessService _shopAccessService;
        private readonly ShopVisitModel _shopVisitModel;
        private readonly IReadOnlyShipRunModel _shipRunModel;

        public ShopPurchaseSystem(
            IShopPurchaseService shopPurchaseService,
            IShopItemSpawnService shopItemSpawnService,
            IShopAccessService shopAccessService,
            ShopVisitModel shopVisitModel,
            IReadOnlyShipRunModel shipRunModel) {
            _shopPurchaseService = shopPurchaseService;
            _shopItemSpawnService = shopItemSpawnService;
            _shopAccessService = shopAccessService;
            _shopVisitModel = shopVisitModel;
            _shipRunModel = shipRunModel;
        }

        // The client is not trusted: its window may have stayed open, or the command was sent by hand.
        public void ServerPurchase(ICrewWallet wallet, int entryIndex, IShopBuyer buyer) {
            if (TryGetReachableVisit(buyer, out ShopKioskVisit visit) == false)
                return;

            ShopPurchaseResult result = _shopPurchaseService.Evaluate(wallet.Balance, entryIndex);
            if (result.Status != ShopPurchaseStatus.Success)
                return;

            if (wallet.ServerTrySpend(result.Price) == false)
                return;

            _shopItemSpawnService.SpawnAtDelivery(result.ItemPrefab, visit.DeliveryPoint);
            // A module bought here sells back at full price at this station.
            ShipItem module = result.ItemPrefab != null ? result.ItemPrefab.GetComponent<ShipItem>() : null;
            if (module != null && module.Module != null)
                wallet.ServerRecordPurchase(module.Module.Id, _shipRunModel.LoopIndex);
        }

        private bool TryGetReachableVisit(IShopBuyer buyer, out ShopKioskVisit visit) =>
            _shopVisitModel.TryGetVisit(buyer.Identity, out visit)
            && visit.Kiosk != null
            && _shopAccessService.Evaluate(buyer.Position, buyer.IsAlive, visit.Kiosk.position, visit.WorksInFlight, ShopAccessRange.Purchase) == ShopAccessStatus.Allowed;
    }
}
