using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Generated;
using Features.ShopModule.Scripts.Core;
using Features.ShopModule.Scripts.Data;

namespace Features.ShopModule.Scripts.Systems {
    // Server: sells a module installed on the ship at the kiosk the seller opened: full price when the crew bought it at
    // this station (the purchase is struck off), half otherwise. Whoever sits at it stands up, the socket is left empty
    // and the crew wallet gets the money.
    public sealed class ShopSaleSystem : IShopSaleSystem {
        private readonly IShopSaleRule _shopSaleRule;
        private readonly IShopAccessService _shopAccessService;
        private readonly ShopVisitModel _shopVisitModel;
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly IShipRunBindingModel _shipRunBindingModel;

        public ShopSaleSystem(IShopSaleRule shopSaleRule, IShopAccessService shopAccessService, ShopVisitModel shopVisitModel,
                              IReadOnlyShipRunModel shipRunModel, IShipRunBindingModel shipRunBindingModel) {
            _shopSaleRule = shopSaleRule;
            _shopAccessService = shopAccessService;
            _shopVisitModel = shopVisitModel;
            _shipRunModel = shipRunModel;
            _shipRunBindingModel = shipRunBindingModel;
        }

        // The client is not trusted: its window may have stayed open, or the command was sent by hand.
        public void ServerSell(ICrewWallet wallet, IShopBuyer seller, string socketId) {
            if (IsAtReachableKiosk(seller) == false || TryFindSocket(socketId, out ShipSocket socket) == false)
                return;

            if (socket.CanUninstall == false || socket.TryGetInstalledModule(out ModuleDefinition module) == false)
                return;

            bool isBoughtHere = wallet.ServerTakeBoughtHere(module.Id, _shipRunModel.LoopIndex);
            long price = _shopSaleRule.Evaluate(module.Price, isBoughtHere);
            socket.ServerClearInstall();
            wallet.ServerEarn(price);
        }

        private bool TryFindSocket(string socketId, out ShipSocket found) {
            found = null;
            ShipBase ship = _shipRunBindingModel.Ship;
            if (ship == null || string.IsNullOrEmpty(socketId))
                return false;

            foreach (ShipSocket socket in ship.Sockets) {
                if (socket != null && socket.SocketId == socketId) {
                    found = socket;
                    return true;
                }
            }

            return false;
        }

        private bool IsAtReachableKiosk(IShopBuyer seller) =>
            seller != null
            && _shopVisitModel.TryGetVisit(seller.Identity, out ShopKioskVisit visit)
            && visit.Kiosk != null
            && _shopAccessService.Evaluate(seller.Position, seller.IsAlive, visit.Kiosk.position, visit.WorksInFlight, ShopAccessRange.Purchase) == ShopAccessStatus.Allowed;
    }
}
