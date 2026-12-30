using Features.DiveModule;
using Features.RunLogModule.Contracts;
using Features.ShopModule.Scripts.Core;

namespace Features.ShopModule.Scripts.Systems {
    public sealed class CrystalSaleSystem : ICrystalSaleSystem {
        private readonly ICrewWalletBindingModel _crewWalletBindingModel;
        private readonly IRunLog _runLog;

        public CrystalSaleSystem(ICrewWalletBindingModel crewWalletBindingModel, IRunLog runLog) {
            _crewWalletBindingModel = crewWalletBindingModel;
            _runLog = runLog;
        }

        public long ServerSell(PlayerCrystals crystals, int count) {
            // With no wallet to pay into, the player keeps them.
            if (_crewWalletBindingModel.IsBound == false)
                return 0;

            long sold = crystals.ServerTakeCrystals(count);
            if (sold > 0) {
                _crewWalletBindingModel.Wallet.ServerEarn(sold);
                _runLog.Count("sold_worth", crystals.connectionToClient, sold);
            }

            return sold;
        }
    }
}
