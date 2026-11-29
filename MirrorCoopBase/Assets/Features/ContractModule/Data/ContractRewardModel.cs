using System;

namespace Features.ContractModule.Data {
    // Server: a contract the crew delivered pays its reward; whoever keeps the crew's money (the shop's wallet) listens.
    public sealed class ContractRewardModel {
        public event Action<long> OnRewardEarned;

        public void ServerEarn(long reward) =>
            OnRewardEarned?.Invoke(reward);
    }
}
