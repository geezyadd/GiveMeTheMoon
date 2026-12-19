using Features.DiveModule;
using Features.ShopModule.Scripts.Core;

namespace Features.ShopModule.Scripts.Systems {
    public sealed class CrystalSaleSystem : ICrystalSaleSystem {
        private readonly ICrewWalletBindingModel _crewWalletBindingModel;

        public CrystalSaleSystem(ICrewWalletBindingModel crewWalletBindingModel) =>
            _crewWalletBindingModel = crewWalletBindingModel;

        public void ServerSellAll(PlayerCrystals crystals) {
            // With no wallet to pay into, the player keeps them.
            if (_crewWalletBindingModel.IsBound == false)
                return;

            long worth = crystals.ServerTakeAll();
            if (worth > 0)
                _crewWalletBindingModel.Wallet.ServerEarn(worth);
        }
    }
}
