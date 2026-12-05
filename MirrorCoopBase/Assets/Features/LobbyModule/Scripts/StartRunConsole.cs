using Features.GrabModule.Scripts;
using Game.Connection;
using Mirror;
using Zenject;

namespace Features.LobbyModule.Scripts {
    // The start console on the lobby island: the host aims at it and presses the interact key to start the run; for
    // everyone else it only shows that the host starts it.
    public sealed class StartRunConsole : InteractableBase {
        private IConnectionSessionService _connectionSession;

        [Inject]
        private void InjectDependencies(IConnectionSessionService connectionSession) =>
            _connectionSession = connectionSession;

        public override bool CanUse(NetworkIdentity user, GrabController grab) =>
            IsHostPlayer(user) && _connectionSession.CanStartGame;

        public override void ServerUse(NetworkIdentity user, GrabController grab) {
            if (CanUse(user, grab))
                _connectionSession.StartGame();
        }

        // The host's own player is the one whose server connection is local.
        private static bool IsHostPlayer(NetworkIdentity user) =>
            NetworkServer.active && user != null && user.connectionToClient is LocalConnectionToClient;
    }
}
