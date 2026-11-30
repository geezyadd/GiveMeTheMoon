namespace Features.ContractModule.Scripts.Core {
    // Whether a player may use the contract board: only alive and close to it. Unlike the shop the board opens in
    // any phase, so a player still at the board after takeoff sees why the contract is locked.
    public sealed class ContractBoardAccessRule : IContractBoardAccessRule {
        public ContractBoardAccessStatus Evaluate(bool isAlive, float distance, float maxDistance) {
            if (isAlive == false)
                return ContractBoardAccessStatus.Dead;

            return distance > maxDistance ? ContractBoardAccessStatus.TooFar : ContractBoardAccessStatus.Allowed;
        }

        // The window must not flicker at the open distance, and a request from an open window must not be refused.
        public bool IsDistanceOrderValid(float openDistance, float keepOpenDistance, float requestDistance) =>
            openDistance < keepOpenDistance && keepOpenDistance <= requestDistance;
    }
}
