using UnityEngine;

namespace Features.ContractModule.Scripts.Core {
    public interface IContractBoardAccessService {
        public ContractBoardAccessStatus Evaluate(Vector3 playerPosition, bool isAlive, Vector3 boardPosition, ContractBoardAccessRange range);
    }
}
