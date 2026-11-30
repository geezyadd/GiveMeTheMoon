using System;
using Features.CameraModule.Scripts.Models;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.UI;
using Features.GameFlowStateMachineModule.Scripts;
using Features.GameFlowStateMachineModule.Scripts.States;
using Features.InputModule.Realization.Scripts.Generated;
using Features.MvpModule;
using Features.PlayerLifeModule.Scripts;
using Zenject;

namespace Features.ContractModule.Scripts.Systems {
    // Opens and closes the board window with its model: walking off and a free cursor while it is open; Esc, the end
    // of the session, the local player's death or the board model going away close it.
    public sealed class ContractBoardWindowSystem : IInitializable, IDisposable {
        private readonly IInputService _inputService;
        private readonly IWindowsService _windowsService;
        private readonly IGameFlowStateMachineService _gameFlowStateMachineService;
        private readonly IReadOnlyContractBoardModel _contractBoardModel;
        private readonly ContractBoardWindowModel _contractBoardWindowModel;
        private readonly CursorModel _cursorModel;
        private readonly IPlayerLifeQuery _playerLifeQuery;

        public ContractBoardWindowSystem(
            IInputService inputService,
            IWindowsService windowsService,
            IGameFlowStateMachineService gameFlowStateMachineService,
            IReadOnlyContractBoardModel contractBoardModel,
            ContractBoardWindowModel contractBoardWindowModel,
            CursorModel cursorModel,
            IPlayerLifeQuery playerLifeQuery) {
            _inputService = inputService;
            _windowsService = windowsService;
            _gameFlowStateMachineService = gameFlowStateMachineService;
            _contractBoardModel = contractBoardModel;
            _contractBoardWindowModel = contractBoardWindowModel;
            _cursorModel = cursorModel;
            _playerLifeQuery = playerLifeQuery;
        }

        public void Initialize() {
            _inputService.CloseWindow.Performed += OnCloseWindowPressed;
            _gameFlowStateMachineService.StateExited += OnGameFlowStateExited;
            _contractBoardModel.OnAvailableChanged += OnBoardAvailableChanged;
            _contractBoardWindowModel.OnOpenChanged += OnWindowOpenChanged;
            _playerLifeQuery.OnLocalStateChanged += OnLocalLifeStateChanged;
        }

        public void Dispose() {
            _inputService.CloseWindow.Performed -= OnCloseWindowPressed;
            _gameFlowStateMachineService.StateExited -= OnGameFlowStateExited;
            _contractBoardModel.OnAvailableChanged -= OnBoardAvailableChanged;
            _contractBoardWindowModel.OnOpenChanged -= OnWindowOpenChanged;
            _playerLifeQuery.OnLocalStateChanged -= OnLocalLifeStateChanged;
            _contractBoardWindowModel.Close();
        }

        private void OpenWindow() {
            _windowsService.OpenWindow<ContractBoardWindow>();
            _inputService.DisableMovementMap();
            _cursorModel.RequestFreeCursor();
        }

        private void CloseWindow() {
            IWindow window = _windowsService.GetWindow(typeof(ContractBoardWindow));
            if (window.WindowStatus != WindowStatus.Closed)
                _windowsService.CloseWindow<ContractBoardWindow>();

            _inputService.EnableMovementMap();
            _cursorModel.ReleaseFreeCursor();
        }

        private void OnCloseWindowPressed() =>
            _contractBoardWindowModel.Close();

        private void OnGameFlowStateExited(Type stateType) {
            if (stateType == typeof(SessionGameFlowState))
                _contractBoardWindowModel.Close();
        }

        private void OnBoardAvailableChanged() {
            if (_contractBoardModel.IsAvailable == false)
                _contractBoardWindowModel.Close();
        }

        private void OnLocalLifeStateChanged(PlayerLifeState state) {
            if (state == PlayerLifeState.Dead)
                _contractBoardWindowModel.Close();
        }

        private void OnWindowOpenChanged() {
            if (_contractBoardWindowModel.IsOpen)
                OpenWindow();
            else
                CloseWindow();
        }
    }
}
