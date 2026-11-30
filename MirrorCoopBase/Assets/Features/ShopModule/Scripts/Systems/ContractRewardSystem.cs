using System;
using Features.ContractModule.Data;
using Features.ShopModule.Scripts.Core;
using Zenject;

namespace Features.ShopModule.Scripts.Systems {
    // Server: a delivered contract pays its reward into the crew wallet (the contract module only says it was earned).
    public sealed class ContractRewardSystem : IInitializable, IDisposable {
        private readonly ContractRewardModel _contractRewardModel;
        private readonly ICrewWalletBindingModel _crewWalletBindingModel;

        public ContractRewardSystem(ContractRewardModel contractRewardModel, ICrewWalletBindingModel crewWalletBindingModel) {
            _contractRewardModel = contractRewardModel;
            _crewWalletBindingModel = crewWalletBindingModel;
        }

        public void Initialize() =>
            _contractRewardModel.OnRewardEarned += OnRewardEarned;

        public void Dispose() =>
            _contractRewardModel.OnRewardEarned -= OnRewardEarned;

        // A delivery needs the ship at a station in the game scene, where the wallet is bound.
        private void OnRewardEarned(long reward) {
            if (!_crewWalletBindingModel.IsBound)
                throw new InvalidOperationException($"A contract paid {reward} with no crew wallet bound on the server.");

            _crewWalletBindingModel.Wallet.ServerEarn(reward);
        }
    }
}
