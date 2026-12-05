using System;
using System.Threading.Tasks;
using Features.ConfirmDialogModule;
using Features.GameFlowStateMachineModule.Scripts;
using Features.GameFlowStateMachineModule.Scripts.States;
using Features.LoadingScreenModule.Contracts;
using Features.MvpModule;
using Game.Connection;
using UnityEngine;

namespace Features.LobbyModule.Scripts {
    // Leave asks "Are you sure?" first; Yes fades to the loading screen, stops the session and goes to the menu.
    public sealed class LeaveSessionPresenter : PresenterBehaviour<LeaveSessionViewBase> {
        private const string CONFIRM_MESSAGE = "Leave the session?";

        private readonly IConnectionSessionService _connectionSession;
        private readonly IGameFlowStateMachineService _gameFlowStateMachine;
        private readonly ILoadingScreenService _loadingScreen;
        private readonly IConfirmDialogService _confirmDialog;
        private bool _isBusy;

        public LeaveSessionPresenter(
            IConnectionSessionService connectionSession,
            IGameFlowStateMachineService gameFlowStateMachine,
            ILoadingScreenService loadingScreen,
            IConfirmDialogService confirmDialog) {
            _connectionSession = connectionSession;
            _gameFlowStateMachine = gameFlowStateMachine;
            _loadingScreen = loadingScreen;
            _confirmDialog = confirmDialog;
        }

        protected override void OnViewSet() {
            View.OnLeaveClicked += OnLeaveClicked;
        }

        protected override void OnDisposed() {
            View.OnLeaveClicked -= OnLeaveClicked;
        }

        void OnLeaveClicked() {
            if (_isBusy == false)
                _confirmDialog.Show(new ConfirmDialogRequest(CONFIRM_MESSAGE, OnLeaveConfirmed));
        }

        void OnLeaveConfirmed() =>
            _ = LeaveAsync();

        async Task LeaveAsync() {
            if (_isBusy)
                return;

            _isBusy = true;
            if (View != null && View.IsViewDisposed == false)
                View.SetInteractable(false);

            try {
                await _loadingScreen.FadeInAsync();
                await _connectionSession.StopToMenuAsync();
                await _gameFlowStateMachine.EnterAsync<MenuGameFlowState>();
            }
            catch (Exception exception) {
                Debug.LogException(exception);
            }
            finally {
                _loadingScreen.FadeOut();
                _isBusy = false;
                if (View != null && View.IsViewDisposed == false)
                    View.SetInteractable(true);
            }
        }
    }
}
