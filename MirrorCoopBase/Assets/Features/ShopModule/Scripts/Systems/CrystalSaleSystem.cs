using Features.DiveModule;
using Features.ShopModule.Scripts.Core;

namespace Features.ShopModule.Scripts.Systems {
    public sealed class CrystalSaleSystem : ICrystalSaleSystem {
        private readonly ICrewWalletBindingModel _crewWalletBindingModel;

        public CrystalSaleSystem(ICrewWalletBindingModel crewWalletBindingModel) =>
            _crewWalletBindingModel = crewWalletBindingModel;

        public long ServerSell(PlayerCrystals crystals, long worth) {
            // With no wallet to pay into, the player keeps them.
            if (_crewWalletBindingModel.IsBound == false)
                return 0;

            long sold = crystals.ServerTake(worth);
            if (sold > 0)
                _crewWalletBindingModel.Wallet.ServerEarn(sold);

            return sold;
        }
    }
}
