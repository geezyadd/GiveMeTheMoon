using System;
using Features.ConstellationSearchModule.Scripts.UI;
using Features.GameFlowStateMachineModule.Scripts;
using Features.GameFlowStateMachineModule.Scripts.States;
using Features.MvpModule;
using Zenject;

namespace Features.ConstellationSearchModule.Scripts.Systems {
    // Keeps the chart window open for the whole session, the lobby included (it shows nothing while no chart is asked for).
    public sealed class ConstellationChartWindowSystem : IInitializable, IDisposable {
        private readonly IWindowsService _windowsService;
        private readonly IGameFlowStateMachineService _gameFlowStateMachineService;

        public ConstellationChartWindowSystem(IWindowsService windowsService, IGameFlowStateMachineService gameFlowStateMachineService) {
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

            IWindow window = _windowsService.GetWindow(typeof(ConstellationChartWindow));
            if (window != null && window.WindowStatus != WindowStatus.Closed)
                _windowsService.CloseWindow<ConstellationChartWindow>();
        }

        private void Open() {
            IWindow window = _windowsService.GetWindow(typeof(ConstellationChartWindow));
            if (window == null)
                return;

            if (window.WindowStatus == WindowStatus.Closed)
                _windowsService.OpenWindow<ConstellationChartWindow>();
            else if (window.WindowStatus == WindowStatus.Hidden)
                _windowsService.ShowWindow<ConstellationChartWindow>();
        }
    }
}
