using Mirror;
using UnityEngine;

namespace Features.ContractModule.Scripts.Server {
    // The player behind a board request as the server sees them now.
    public readonly struct ContractBoardRequester {
        public NetworkIdentity Identity { get; }
        public Vector3 Position { get; }
        public bool IsAlive { get; }

        public ContractBoardRequester(NetworkIdentity identity, Vector3 position, bool isAlive) {
            Identity = identity;
            Position = position;
            IsAlive = isAlive;
        }
    }
}
