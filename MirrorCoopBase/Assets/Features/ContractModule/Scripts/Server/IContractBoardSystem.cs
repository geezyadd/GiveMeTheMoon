using Features.ContractModule.Scripts.Core;
using UnityEngine;

namespace Features.ContractModule.Scripts.Server {
    // Server: a player opening a board, taking one of its offers or declining the active contract.
    public interface IContractBoardSystem {
        public bool ServerOpen(ContractBoardRequester requester, Transform board);
        public ContractRequestStatus ServerTake(ContractBoardRequester requester, int offerIndex);
        public ContractRequestStatus ServerDecline(ContractBoardRequester requester);
    }
}
