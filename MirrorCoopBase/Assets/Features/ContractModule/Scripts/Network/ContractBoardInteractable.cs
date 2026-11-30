using Features.GrabModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.ContractModule.Scripts.Network {
    // The station's contract board, part of the landing pad next to the shop kiosk, so it appears, moves and
    // disappears with the pad; the player's ContractBoardUser decides whether this player may open it.
    public sealed class ContractBoardInteractable : InteractableBase {
        private const string MISSING_USER_ERROR = "{0} has no " + nameof(ContractBoardUser) + ".";

        private NetworkIdentity _lastUser;
        private ContractBoardUser _lastBoardUser;

        public override bool CanUse(NetworkIdentity user, GrabController grab) =>
            FindBoardUser(user).CanOpenBoardAt(transform);

        public override void ServerUse(NetworkIdentity user, GrabController grab) =>
            FindBoardUser(user).ServerOpenBoard(this);

        // The aim asks every frame while the board is under the crosshair: the lookup runs once per user.
        private ContractBoardUser FindBoardUser(NetworkIdentity user) {
            if (user == _lastUser)
                return _lastBoardUser;

            if (user.TryGetComponent(out ContractBoardUser boardUser) == false)
                throw new MissingComponentException(string.Format(MISSING_USER_ERROR, user.name));

            _lastUser = user;
            _lastBoardUser = boardUser;
            return boardUser;
        }
    }
}
