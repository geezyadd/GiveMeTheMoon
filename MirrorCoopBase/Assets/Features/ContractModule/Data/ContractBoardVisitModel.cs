using System.Collections.Generic;
using Mirror;
using UnityEngine;

namespace Features.ContractModule.Data {
    // Server side: the board each player last opened, so a take or a decline is checked against that board.
    // Session-only: a rejoining player opens the board again.
    public sealed class ContractBoardVisitModel {
        private readonly Dictionary<NetworkIdentity, Transform> _visits = new();

        public void SetVisit(NetworkIdentity player, Transform board) =>
            _visits[player] = board;

        public void RemoveVisit(NetworkIdentity player) =>
            _visits.Remove(player);

        public bool TryGetVisit(NetworkIdentity player, out Transform board) =>
            _visits.TryGetValue(player, out board);
    }
}
