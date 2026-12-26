using System.Collections.Generic;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts.Models;
using Features.GrabModule.Scripts;
using Features.PlayerLifeModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DioramaModule.Level {
    // Whoever is inside the level only runs and jumps: the hands are empty (the server puts the item away, so every peer
    // sees it, and gives it back outside), and on the player's own peer every other action is locked and the view is
    // first person.
    public sealed class DioramaRunnerMode : MonoBehaviour {
        [SerializeField] private DioramaWater _level;

        private readonly HashSet<NetworkIdentity> _runners = new();
        private readonly List<NetworkIdentity> _left = new();
        private PlayerActionLockModel _actionLock;
        private IGameCameraService _cameras;
        private bool _isLocalInside;

        [Inject]
        private void InjectDependencies(PlayerActionLockModel actionLock, IGameCameraService cameras) {
            _actionLock = actionLock;
            _cameras = cameras;
        }

        private void Update() {
            NetworkIdentity local = NetworkClient.localPlayer;
            SetLocalInside(local != null && _level.IsInLevel(local));

            if (NetworkServer.active)
                ServerUpdateHands();
        }

        private void OnDisable() =>
            SetLocalInside(false);

        private void SetLocalInside(bool isInside) {
            if (_isLocalInside == isInside)
                return;

            _isLocalInside = isInside;
            _cameras.SetFirstPersonLock(isInside);
            if (isInside)
                _actionLock.Request(this);
            else
                _actionLock.Release(this);
        }

        private void ServerUpdateHands() {
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values)
                if (connection.identity != null && _level.IsInLevel(connection.identity))
                    ServerEmptyHand(connection.identity);

            _left.Clear();
            foreach (NetworkIdentity runner in _runners)
                if (runner == null || (_level.IsInLevel(runner) == false && IsAlive(runner)))
                    _left.Add(runner);

            foreach (NetworkIdentity runner in _left) {
                _runners.Remove(runner);
                if (runner != null && runner.TryGetComponent(out GrabController hand))
                    hand.ServerTakeOut();
            }
        }

        // Asked all the time: a revival inside the level puts the item back into the hand.
        private void ServerEmptyHand(NetworkIdentity player) {
            _runners.Add(player);
            if (player.TryGetComponent(out GrabController hand) && hand.HeldItemNetId != 0)
                hand.ServerPutAway();
        }

        // The dead keep an empty hand; their revival fills it.
        private static bool IsAlive(NetworkIdentity player) =>
            player.TryGetComponent(out PlayerLifeBody life) == false || life.LifeState == PlayerLifeState.Alive;
    }
}
