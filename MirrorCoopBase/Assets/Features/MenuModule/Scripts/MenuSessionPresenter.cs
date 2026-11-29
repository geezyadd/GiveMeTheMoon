using System;
using System.Threading.Tasks;
using Features.GameFlowStateMachineModule.Scripts;
using Features.GameFlowStateMachineModule.Scripts.States;
using Features.LoadingScreenModule.Contracts;
using Features.MvpModule;
using Game.Connection;
using UnityEngine;

namespace Features.MenuModule.Scripts {
    public sealed class MenuSessionPresenter : PresenterBehaviour<MenuSessionViewBase> {
        private readonly IConnectionSessionService _connectionSession;
        private readonly ISteamLobbyService _steamLobby;
        private readonly IGameFlowStateMachineService _gameFlowStateMachine;
        private readonly ConnectionRejectModel _connectionRejectModel;
        private readonly IConnectionRejectMessages _connectionRejectMessages;
        private readonly ILoadingScreenService _loadingScreen;
        private readonly ConnectionConfig _connectionConfig;
        private bool _isBusy;

        public MenuSessionPresenter(
            IConnectionSessionService connectionSession,
            ISteamLobbyService steamLobby,
            IGameFlowStateMachineService gameFlowStateMachine,
            ConnectionRejectModel connectionRejectModel,
            IConnectionRejectMessages connectionRejectMessages,
            ILoadingScreenService loadingScreen,
            ConnectionConfig connectionConfig) {
            _loadingScreen = loadingScreen;
            _connectionConfig = connectionConfig;
            _connectionSession = connectionSession;
            _steamLobby = steamLobby;
            _gameFlowStateMachine = gameFlowStateMachine;
            _connectionRejectModel = connectionRejectModel;
            _connectionRejectMessages = connectionRejectMessages;
        }

        protected override void OnViewSet() {
            View.OnHostClicked += OnHostClicked;
            View.OnJoinClicked += OnJoinClicked;
            View.OnHostSteamClicked += OnHostSteamClicked;
            View.OnJoinSteamClicked += OnJoinSteamClicked;
            _steamLobby.JoinRequested += OnSteamJoinRequested;
            _connectionRejectModel.OnLastRejectionChanged += OnLastRejectionChanged;
            ShowLastRejection();
        }

        protected override void OnDisposed() {
            View.OnHostClicked -= OnHostClicked;
            View.OnJoinClicked -= OnJoinClicked;
            View.OnHostSteamClicked -= OnHostSteamClicked;
            View.OnJoinSteamClicked -= OnJoinSteamClicked;
            _steamLobby.JoinRequested -= OnSteamJoinRequested;
            _connectionRejectModel.OnLastRejectionChanged -= OnLastRejectionChanged;
        }

        void OnHostClicked() =>
            _ = RunAsync(HostAsync);

        void OnJoinClicked() =>
            _ = RunAsync(JoinAsync);

        void OnHostSteamClicked() =>
            _ = RunAsync(HostSteamAsync);

        void OnJoinSteamClicked() =>
            _ = RunAsync(JoinSteamAsync);

        void OnSteamJoinRequested(ulong lobbyId) =>
            _ = RunAsync(() => JoinSteamLobbyAsync(lobbyId));

        // A new attempt clears the rejection; its own status text stays.
        void OnLastRejectionChanged() {
            if (_connectionRejectModel.HasRejection)
                ShowLastRejection();
        }

        void ShowLastRejection() =>
            SetStatus(_connectionRejectModel.HasRejection
                ? _connectionRejectMessages.Describe(_connectionRejectModel.LastRejection)
                : string.Empty);

        async Task HostAsync() {
            await _connectionSession.HostAsync();
            await _gameFlowStateMachine.EnterAsync<SessionGameFlowState>();
        }

        async Task JoinAsync() {
            await _connectionSession.JoinAsync(View.Address);
            await _gameFlowStateMachine.EnterAsync<SessionGameFlowState>();
        }

        async Task HostSteamAsync() {
            await _connectionSession.HostSteamAsync();
            await _gameFlowStateMachine.EnterAsync<SessionGameFlowState>();
        }

        async Task JoinSteamAsync() {
            if (ulong.TryParse(View.Address.Trim(), out ulong lobbyId) == false)
                throw new InvalidOperationException("Enter a Steam lobby id.");

            await JoinSteamLobbyAsync(lobbyId);
        }

        async Task JoinSteamLobbyAsync(ulong lobbyId) {
            await _connectionSession.JoinSteamAsync(lobbyId);
            await _gameFlowStateMachine.EnterAsync<SessionGameFlowState>();
        }

        // A join or host asked for while one is starting or a session runs (a Steam invite accepted after the Join
        // button) is ignored: never a second connection.
        async Task RunAsync(Func<Task> operation) {
            if (_isBusy || _connectionSession.IsSessionActive)
                return;

            _isBusy = true;
            SetInteractable(false);
            SetStatus("Connecting...");

            // The lobby gets a dark hold to settle; a failure uncovers the menu at once.
            float holdSeconds = 0f;
            try {
                await _loadingScreen.FadeInAsync();
                await operation();
                holdSeconds = _connectionConfig.LoadingScreenHoldSeconds;
                if (_steamLobby.CurrentLobbyId.HasValue)
                    SetStatus($"Steam lobby {_steamLobby.CurrentLobbyId.Value}");
                else
                    SetStatus("Connected.");
            }
            catch (Exception exception) {
                Debug.LogException(exception);
                SetStatus(exception.Message);
            }
            finally {
                _isBusy = false;
                SetInteractable(true);
                _loadingScreen.FadeOut(holdSeconds);
            }
        }

        void SetStatus(string message) {
            if (View != null && View.IsViewDisposed == false)
                View.SetStatus(message);
        }

        void SetInteractable(bool interactable) {
            if (View != null && View.IsViewDisposed == false)
                View.SetInteractable(interactable);
        }
    }
}
