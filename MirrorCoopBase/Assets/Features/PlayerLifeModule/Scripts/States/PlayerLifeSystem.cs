using System;
using System.Collections.Generic;
using Features.GameCoreModule.Contracts;
using Features.NetworkModelModule.Scripts;
using Features.PlayerLifeModule.Scripts.Generated;
using Features.ShipModule.Scripts;
using Game.Connection;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlayerLifeModule.Scripts {
    // Server: one life state machine per connected player, the return to the lobby when the whole crew is dead or the
    // ship's hull is destroyed, the revive on a new map and the revive of one player. A scene with a respawn place
    // (PlayerRespawnModel) brings its dead back, so there a dead crew does not go to the lobby.
    public sealed class PlayerLifeSystem : IInitializable, IDisposable, ITickable, IGameplaySession, IPlayerLifeReviver {
        private const string REVIVE_ERROR = "Player {0} cannot be revived: not dead, not spawned or no deck spawn point.";

        private readonly IPlayerBodyRegistry _playerBodyRegistry;
        private readonly PlayerLifeRegistry _playerLifeRegistry;
        private readonly IAllDeadRule _allDeadRule;
        private readonly IPlayerLifeStateMachineFactory _playerLifeStateMachineFactory;
        private readonly IConnectionSessionService _connectionSessionService;
        private readonly PlayerLifeConfiguration _playerLifeConfiguration;
        private readonly IShipDeckSpawnPoints _shipDeckSpawnPoints;
        private readonly IShipHullEvents _shipHullEvents;
        private readonly Dictionary<PlayerLifeBody, IPlayerLifeStateMachine> _machinesByBody = new();
        private readonly List<IPlayerLifeStateMachine> _machines = new();
        private readonly List<PlayerKey> _knownKeys = new();
        private readonly CrewLobbyReturnSchedule _lobbyReturn = new();
        private readonly PlayerRespawnModel _respawnModel;

        public PlayerLifeSystem(
            IPlayerBodyRegistry playerBodyRegistry,
            PlayerLifeRegistry playerLifeRegistry,
            IAllDeadRule allDeadRule,
            IPlayerLifeStateMachineFactory playerLifeStateMachineFactory,
            IConnectionSessionService connectionSessionService,
            PlayerLifeConfiguration playerLifeConfiguration,
            IShipDeckSpawnPoints shipDeckSpawnPoints,
            IShipHullEvents shipHullEvents,
            PlayerRespawnModel respawnModel) {
            _respawnModel = respawnModel;
            _playerBodyRegistry = playerBodyRegistry;
            _playerLifeRegistry = playerLifeRegistry;
            _allDeadRule = allDeadRule;
            _playerLifeStateMachineFactory = playerLifeStateMachineFactory;
            _connectionSessionService = connectionSessionService;
            _playerLifeConfiguration = playerLifeConfiguration;
            _shipDeckSpawnPoints = shipDeckSpawnPoints;
            _shipHullEvents = shipHullEvents;
        }

        public void Initialize() {
            _playerBodyRegistry.OnServerBodyAdded += OnServerBodyAdded;
            _playerBodyRegistry.OnServerBodyRemoved += OnServerBodyRemoved;
            _playerLifeRegistry.OnPlayerAdded += OnLifeRecordAdded;
            _connectionSessionService.OnMapReady += OnMapReady;
            _shipHullEvents.OnDestroyed += OnShipDestroyed;
        }

        public void Dispose() {
            _playerBodyRegistry.OnServerBodyAdded -= OnServerBodyAdded;
            _playerBodyRegistry.OnServerBodyRemoved -= OnServerBodyRemoved;
            _playerLifeRegistry.OnPlayerAdded -= OnLifeRecordAdded;
            _connectionSessionService.OnMapReady -= OnMapReady;
            _shipHullEvents.OnDestroyed -= OnShipDestroyed;
        }

        public void Tick() {
            if (NetworkServer.active == false || _lobbyReturn.TryConsume(Time.time) == false)
                return;

            _connectionSessionService.ReturnToLobby();
        }

        public void ServerReviveAll() {
            if (NetworkServer.active == false)
                throw new InvalidOperationException(nameof(ServerReviveAll) + " can only be called on the server.");

            for (int i = 0; i < _machines.Count; i++)
                _machines[i].Revive();

            EvaluateAllDead();
        }

        public bool CanServerRevive(PlayerKey key) =>
            NetworkServer.active
            && TryFindMachine(key, out _, out IPlayerLifeStateMachine machine)
            && machine.State == PlayerLifeState.Dead
            && _shipDeckSpawnPoints.HasSpawnPoint;

        public void ServerRevive(PlayerKey key) {
            if (CanServerRevive(key) == false)
                throw new InvalidOperationException(string.Format(REVIVE_ERROR, key));

            ServerReviveAt(key, _shipDeckSpawnPoints.TakeSpawnPose());
        }

        public void ServerReviveAt(PlayerKey key, Pose pose) {
            if (TryFindMachine(key, out PlayerLifeBody body, out IPlayerLifeStateMachine machine) == false
                || machine.State != PlayerLifeState.Dead)
                throw new InvalidOperationException(string.Format(REVIVE_ERROR, key));

            // Moved while still dead (frozen, or limp behind the black screen): it comes alive already in its new place.
            body.ServerTeleport(pose);
            machine.Revive();
        }

        public void CleanupGameplay() {
            _lobbyReturn.Cancel();
            // Leaving the session: the next host starts with fresh records (alive, full health).
            for (int i = 0; i < _knownKeys.Count; i++)
                _playerLifeRegistry.Remove(_knownKeys[i]);

            _knownKeys.Clear();
        }

        public void RestartGameplay() {
            _lobbyReturn.Cancel();
            if (NetworkServer.active)
                ServerReviveAll();
        }

        private void OnServerBodyAdded(PlayerLifeBody body) {
            IPlayerLifeStateMachine machine = _playerLifeStateMachineFactory.Create(body, body.Damageable);
            _machinesByBody.Add(body, machine);
            _machines.Add(machine);
            machine.OnStateChanged += OnLifeStateChanged;
            machine.Start();
            // The lobby is between runs: a player whose record stayed dead while offline (died, left, came back) joins alive.
            if (_connectionSessionService.IsInLobby)
                machine.Revive();

            EvaluateAllDead();
        }

        private void OnServerBodyRemoved(PlayerLifeBody body) {
            if (_machinesByBody.Remove(body, out IPlayerLifeStateMachine machine) == false)
                return;

            machine.OnStateChanged -= OnLifeStateChanged;
            machine.Stop();
            _machines.Remove(machine);
            EvaluateAllDead();
        }

        private bool TryFindMachine(PlayerKey key, out PlayerLifeBody body, out IPlayerLifeStateMachine machine) {
            body = null;
            machine = null;
            foreach (KeyValuePair<PlayerLifeBody, IPlayerLifeStateMachine> pair in _machinesByBody) {
                if (pair.Key.Key.Equals(key) == false)
                    continue;

                body = pair.Key;
                machine = pair.Value;
                return true;
            }

            return false;
        }

        private void OnLifeRecordAdded(PlayerKey key, IReadOnlyPlayerLifeModel model) =>
            _knownKeys.Add(key);

        private void OnLifeStateChanged() =>
            EvaluateAllDead();

        // Every map change (back to the lobby, or a new run) starts with everyone alive.
        private void OnMapReady() {
            if (NetworkServer.active)
                ServerReviveAll();
        }

        // The same exit as the whole crew dead: the crew sees the loss for the same delay, then goes to the lobby.
        private void OnShipDestroyed() =>
            _lobbyReturn.RequestShipLost(Time.time + _playerLifeConfiguration.AllDeadReturnDelay);

        private void EvaluateAllDead() =>
            _lobbyReturn.SetAllDead(
                _respawnModel.IsOn == false && _allDeadRule.AreAllDead(_machines),
                Time.time + _playerLifeConfiguration.AllDeadReturnDelay);
    }
}
