namespace Features.ContractModule.Scripts.Core {
    public interface IContractBoardAccessRule {
        public ContractBoardAccessStatus Evaluate(bool isAlive, float distance, float maxDistance);
        public bool IsDistanceOrderValid(float openDistance, float keepOpenDistance, float requestDistance);
    }
}
