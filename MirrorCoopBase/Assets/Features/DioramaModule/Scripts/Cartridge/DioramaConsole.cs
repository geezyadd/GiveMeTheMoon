using Features.DioramaModule.Level;
using Features.DiveModule.Progress;
using Features.GrabModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.DioramaModule.Cartridge {
    // The console beside a television: the cartridge put into it switches the television's level on, and the level won gives
    // the crew a blueprint, once. The levels take two, so a player who is alone gets it for the cartridge itself.
    public sealed class DioramaConsole : InteractableBase {
        private const int PLAYERS_FOR_A_LEVEL = 2;

        [Tooltip("In the scene: the cartridge this console takes.")]
        [SerializeField] private DioramaCartridge _cartridge;
        [Tooltip("In the scene: the dive's progress the blueprint goes to.")]
        [SerializeField] private DiveProgress _progress;
        [SerializeField] private DioramaGoal _goal;
        [Tooltip("Where the cartridge stands once it is in.")]
        [SerializeField] private Transform _slot;
        [Tooltip("Cannot be aimed at any more once it is loaded.")]
        [SerializeField] private Collider _collider;

        [SyncVar] private bool _isLoaded;

        private bool _isBlueprintGiven;

        public Transform Slot => _slot;
        public bool IsLoaded => _isLoaded;

        public override void OnStartServer() =>
            _goal.ServerReached += ServerGiveBlueprint;

        public override void OnStopServer() =>
            _goal.ServerReached -= ServerGiveBlueprint;

        public override bool CanUse(NetworkIdentity user, GrabController grab) =>
            _isLoaded == false && _cartridge.IsCarriedBy(user);

        public override void ServerUse(NetworkIdentity user, GrabController grab) {
            _cartridge.ServerPutInto(netIdentity);
            _isLoaded = true;
        }

        // Also when the other player leaves halfway.
        private void Update() {
            _collider.enabled = _isLoaded == false;
            if (isServer && _isLoaded && _isBlueprintGiven == false && CountPlayers() < PLAYERS_FOR_A_LEVEL)
                ServerGiveBlueprint();
        }

        // Won on a television a debug checkbox switched on, it gives nothing.
        private void ServerGiveBlueprint() {
            if (_isLoaded == false || _isBlueprintGiven)
                return;

            _isBlueprintGiven = true;
            _progress.ServerAddBlueprint(_slot.position);
        }

        private static int CountPlayers() {
            int count = 0;
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values)
                if (connection.identity != null)
                    count++;

            return count;
        }
    }
}
