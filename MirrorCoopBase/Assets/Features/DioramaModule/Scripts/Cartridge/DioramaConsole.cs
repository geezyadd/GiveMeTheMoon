using System;
using System.Linq;
using Features.DioramaModule.Stand;
using Features.DiveModule.Progress;
using Features.GrabModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DioramaModule.Cartridge {
    // The console beside the television: the cartridge put into it switches its game on, and the game won gives the crew a
    // blueprint, once. It takes one cartridge at a time and throws it out after its game, then the next one fits. The games
    // take two, so a player who is alone gets the blueprint for the cartridge itself. The television can be aimed at as well.
    public sealed class DioramaConsole : InteractableBase {
        private const int PLAYERS_FOR_A_LEVEL = 2;
        private const int NO_GAME = -1;

        [Tooltip("In the scene: the games in their order.")]
        [SerializeField] private DioramaGame[] _games = Array.Empty<DioramaGame>();
        [Tooltip("In the scene: the dive's progress the blueprint goes to.")]
        [SerializeField] private DiveProgress _progress;
        [Tooltip("Where the cartridge stands once it is in.")]
        [SerializeField] private Transform _slot;
        [Tooltip("Cannot be aimed at while it is loaded.")]
        [SerializeField] private Collider _collider;
        [Tooltip("The same around the television.")]
        [SerializeField] private Collider _televisionCollider;
        [SerializeField] private Outline _televisionOutline;
        [Tooltip("Which pad is whose; there while a game is on.")]
        [SerializeField] private GameObject _padLabels;
        [Tooltip("The cartridge stays in this long after the blueprint is given, seconds: the winner has to get out first.")]
        [SerializeField, Min(0f)] private float _throwOutSeconds = 8f;

        [SyncVar] private int _game = NO_GAME;

        private DioramaStandsModel _standsModel;
        private Action[] _wins;
        private bool _isBlueprintGiven;
        private float _throwOutTime;

        public Transform Slot => _slot;
        private bool IsLoaded => _game != NO_GAME;

        [Inject]
        private void InjectDependencies(DioramaStandsModel standsModel) =>
            _standsModel = standsModel;

        public override void OnStartServer() {
            _wins = _games.Select((_, game) => (Action)(() => ServerWin(game))).ToArray();
            for (int i = 0; i < _games.Length; i++)
                _games[i].Goal.ServerReached += _wins[i];
        }

        public override void OnStopServer() {
            for (int i = 0; i < _games.Length; i++)
                _games[i].Goal.ServerReached -= _wins[i];
        }

        // The television is one: the level before has to be gone first. The debug window's game waits for the cartridge's.
        public bool IsWanted(DioramaStand stand) {
            int wanted = IsLoaded ? _game : _standsModel.Game;
            return wanted >= 0 && wanted < _games.Length && _games[wanted].Stand == stand
                && _games.All(game => game.Stand == stand || game.Stand.IsLevelOn == false);
        }

        public override bool CanUse(NetworkIdentity user, GrabController grab) =>
            IsLoaded == false && FindCarriedGame(user) != NO_GAME;

        public override void ServerUse(NetworkIdentity user, GrabController grab) {
            int game = FindCarriedGame(user);
            _games[game].Cartridge.ServerPutInto(netIdentity);
            _isBlueprintGiven = false;
            _game = game;
        }

        public override void SetHovered(bool hovered) {
            base.SetHovered(hovered);
            _televisionOutline.enabled = hovered;
        }

        private void Update() {
            _collider.enabled = IsLoaded == false;
            _televisionCollider.enabled = IsLoaded == false;
            _padLabels.SetActive(_games.Any(game => game.Stand.IsLevelOn));
            if (isServer == false || IsLoaded == false)
                return;

            // Also when the other player leaves halfway.
            if (_isBlueprintGiven == false && CountPlayers() < PLAYERS_FOR_A_LEVEL)
                ServerWin(_game);
            else if (_isBlueprintGiven && Time.time >= _throwOutTime)
                ServerThrowOut();
        }

        // Won with no cartridge in (the debug window's game), it gives nothing.
        private void ServerWin(int game) {
            if (_game != game || _isBlueprintGiven)
                return;

            _isBlueprintGiven = true;
            _games[game].Cartridge.ServerMarkWon();
            _throwOutTime = Time.time + _throwOutSeconds;
            _progress.ServerAddBlueprint(_slot.position);
        }

        private void ServerThrowOut() {
            _games[_game].Cartridge.ServerSpend();
            _game = NO_GAME;
        }

        private int FindCarriedGame(NetworkIdentity user) =>
            Array.FindIndex(_games, game => game.Cartridge.IsCarriedBy(user));

        private static int CountPlayers() {
            int count = 0;
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values)
                if (connection.identity != null)
                    count++;

            return count;
        }
    }
}
