using System;
using Features.ContractModule.Scripts.UI;
using Features.GameFlowStateMachineModule.Scripts;
using Features.GameFlowStateMachineModule.Scripts.States;
using Features.MvpModule;
using Zenject;

namespace Features.ContractModule.Scripts.Systems {
    // Keeps the contract HUD open for the whole session (it shows nothing while no contract point stands in the field).
    public sealed class ContractHudWindowSystem : IInitializable, IDisposable {
        private readonly IWindowsService _windowsService;
        private readonly IGameFlowStateMachineService _gameFlowStateMachineService;

        public ContractHudWindowSystem(IWindowsService windowsService, IGameFlowStateMachineService gameFlowStateMachineService) {
            _windowsService = windowsService;
            _gameFlowStateMachineService = gameFlowStateMachineService;
        }

        public void Initialize() {
            _gameFlowStateMachineService.StateEntered += OnStateEntered;
            _gameFlowStateMachineService.StateExited += OnStateExited;
            if (_gameFlowStateMachineService.CurrentStateType == typeof(SessionGameFlowState))
                Open();
        }

        public void Dispose() {
            _gameFlowStateMachineService.StateEntered -= OnStateEntered;
            _gameFlowStateMachineService.StateExited -= OnStateExited;
        }

        private void OnStateEntered(Type stateType) {
            if (stateType == typeof(SessionGameFlowState))
                Open();
        }

        private void OnStateExited(Type stateType) {
            if (stateType != typeof(SessionGameFlowState))
                return;

            IWindow window = _windowsService.GetWindow(typeof(ContractHudWindow));
            if (window != null && window.WindowStatus != WindowStatus.Closed)
                _windowsService.CloseWindow<ContractHudWindow>();
        }

        private void Open() {
            IWindow window = _windowsService.GetWindow(typeof(ContractHudWindow));
            if (window == null)
                return;

            if (window.WindowStatus == WindowStatus.Closed)
                _windowsService.OpenWindow<ContractHudWindow>();
            else if (window.WindowStatus == WindowStatus.Hidden)
                _windowsService.ShowWindow<ContractHudWindow>();
        }
    }
}
