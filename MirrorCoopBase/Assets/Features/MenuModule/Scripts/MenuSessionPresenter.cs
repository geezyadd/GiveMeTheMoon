using System;
using System.Threading.Tasks;
using Features.GameFlowStateMachineModule.Scripts;
using Features.GameFlowStateMachineModule.Scripts.States;
using Features.LoadingScreenModule.Contracts;
using Features.MenuModule.Scripts.RunSlots;
using Features.MvpModule;
using Features.RunSaveModule.Data;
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
        private readonly RunSlotsWindowModel _runSlots;
        private readonly RunSaveSession _runSave;
        private readonly SteamLaunchInvite _launchInvite;
        private bool _isBusy;

        public MenuSessionPresenter(
            IConnectionSessionService connectionSession,
            ISteamLobbyService steamLobby,
            IGameFlowStateMachineService gameFlowStateMachine,
            ConnectionRejectModel connectionRejectModel,
            IConnectionRejectMessages connectionRejectMessages,
            ILoadingScreenService loadingScreen,
            ConnectionConfig connectionConfig,
            RunSlotsWindowModel runSlots,
            RunSaveSession runSave,
            SteamLaunchInvite launchInvite) {
            _launchInvite = launchInvite;
            _runSlots = runSlots;
            _runSave = runSave;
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
            View.OnHostSteamClicked += _runSlots.Open;
            _runSlots.SlotChosen += OnSlotChosen;
            _steamLobby.JoinRequested += OnSteamJoinRequested;
            _connectionRejectModel.OnLastRejectionChanged += OnLastRejectionChanged;
            ShowLastRejection();
            if (_launchInvite.TryTake(out ulong lobbyId))
                OnSteamJoinRequested(lobbyId);
        }

        protected override void OnDisposed() {
            View.OnHostClicked -= OnHostClicked;
            View.OnJoinClicked -= OnJoinClicked;
            View.OnHostSteamClicked -= _runSlots.Open;
            _runSlots.SlotChosen -= OnSlotChosen;
            _steamLobby.JoinRequested -= OnSteamJoinRequested;
            _connectionRejectModel.OnLastRejectionChanged -= OnLastRejectionChanged;
        }

        void OnHostClicked() =>
            _ = RunAsync(HostAsync, isSaved: false);

        void OnJoinClicked() =>
            _ = RunAsync(JoinAsync, isSaved: false);

        void OnSlotChosen() =>
            _ = RunAsync(HostSteamAsync, isSaved: true);

        void OnSteamJoinRequested(ulong lobbyId) =>
            _ = RunAsync(() => JoinSteamLobbyAsync(lobbyId), isSaved: false);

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

        async Task JoinSteamLobbyAsync(ulong lobbyId) {
            await _connectionSession.JoinSteamAsync(lobbyId);
            await _gameFlowStateMachine.EnterAsync<SessionGameFlowState>();
        }

        // A join or host asked for while one is starting or a session runs (a Steam invite accepted after the Join
        // button) is ignored: never a second connection.
        // isSaved: the session plays in the chosen save slot.
        async Task RunAsync(Func<Task> operation, bool isSaved) {
            if (_isBusy || _connectionSession.IsSessionActive)
                return;

            _isBusy = true;
            _runSlots.Close();
            if (isSaved == false)
                _runSave.Stop();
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
