using System.Collections.Generic;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Generated;
using Features.ShopModule.Scripts.Core;
using Features.ShopModule.Scripts.Data;
using Zenject;

namespace Features.ShopModule.Scripts.Systems {
    // While the shop window is open: the removable modules installed on this peer's ship and their sale prices, for the
    // window's sale tab (the crew installs, removes and sits down while the window is open, so it is read every frame).
    public sealed class ShopSaleOfferSystem : ITickable {
        private const string MODULE_TYPE_FORMAT = "Module: {0}";

        private readonly ShopModel _shopModel;
        private readonly ShopSaleOfferModel _shopSaleOfferModel;
        private readonly ShopBoughtHereModel _shopBoughtHereModel;
        private readonly IShopSaleRule _shopSaleRule;
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly IShipClientBindingModel _shipClientBindingModel;
        private readonly List<ShopSaleOffer> _offers = new List<ShopSaleOffer>();

        public ShopSaleOfferSystem(ShopModel shopModel, ShopSaleOfferModel shopSaleOfferModel, ShopBoughtHereModel shopBoughtHereModel,
                                   IShopSaleRule shopSaleRule, IReadOnlyShipRunModel shipRunModel,
                                   IShipClientBindingModel shipClientBindingModel) {
            _shopModel = shopModel;
            _shopSaleOfferModel = shopSaleOfferModel;
            _shopBoughtHereModel = shopBoughtHereModel;
            _shopSaleRule = shopSaleRule;
            _shipRunModel = shipRunModel;
            _shipClientBindingModel = shipClientBindingModel;
        }

        public void Tick() {
            if (_shopModel.IsOpen == false)
                return;

            _offers.Clear();
            ShipBase ship = _shipClientBindingModel.Ship;
            if (ship != null) {
                foreach (ShipSocket socket in ship.Sockets)
                    TryAddOffer(socket);
            }

            _shopSaleOfferModel.Set(_offers);
        }

        private void TryAddOffer(ShipSocket socket) {
            if (socket == null || socket.CanUninstall == false || socket.TryGetInstalledModule(out ModuleDefinition module) == false)
                return;

            bool isBoughtHere = _shopBoughtHereModel.IsBoughtHere(module.Id, _shipRunModel.LoopIndex);
            _offers.Add(new ShopSaleOffer(socket.SocketId, module.DisplayName, string.Format(MODULE_TYPE_FORMAT, module.SlotType),
                module.Icon, _shopSaleRule.Evaluate(module.Price, isBoughtHere), isBoughtHere, socket.HasOccupant));
        }
    }
}
