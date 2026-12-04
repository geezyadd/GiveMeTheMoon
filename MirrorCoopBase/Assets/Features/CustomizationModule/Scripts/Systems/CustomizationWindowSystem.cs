using System;
using Features.CameraModule.Scripts.Models;
using Features.CustomizationModule.Scripts.Core;
using Features.CustomizationModule.Scripts.UI;
using Features.GameFlowStateMachineModule.Scripts;
using Features.GameFlowStateMachineModule.Scripts.States;
using Features.InputModule.Realization.Scripts.Generated;
using Features.MvpModule;
using Zenject;

namespace Features.CustomizationModule.Scripts.Systems {
    // Shows the customization window while its model is open: the cursor is free and the local player's movement and
    // look are off meanwhile. Esc and the end of the session close it.
    public sealed class CustomizationWindowSystem : IInitializable, IDisposable {
        private readonly IInputService _inputService;
        private readonly IWindowsService _windowsService;
        private readonly IGameFlowStateMachineService _gameFlowStateMachineService;
        private readonly CustomizationWindowModel _customizationWindowModel;
        private readonly CursorModel _cursorModel;

        public CustomizationWindowSystem(
            IInputService inputService,
            IWindowsService windowsService,
            IGameFlowStateMachineService gameFlowStateMachineService,
            CustomizationWindowModel customizationWindowModel,
            CursorModel cursorModel) {
            _inputService = inputService;
            _windowsService = windowsService;
            _gameFlowStateMachineService = gameFlowStateMachineService;
            _customizationWindowModel = customizationWindowModel;
            _cursorModel = cursorModel;
        }

        public void Initialize() {
            _inputService.CloseWindow.Performed += OnCloseWindowPressed;
            _gameFlowStateMachineService.StateExited += OnGameFlowStateExited;
            _customizationWindowModel.OnOpenChanged += OnWindowOpenChanged;
        }

        public void Dispose() {
            _inputService.CloseWindow.Performed -= OnCloseWindowPressed;
            _gameFlowStateMachineService.StateExited -= OnGameFlowStateExited;
            _customizationWindowModel.OnOpenChanged -= OnWindowOpenChanged;
            _customizationWindowModel.Close();
        }

        private void OpenWindow() {
            _windowsService.OpenWindow<CustomizationWindow>();
            _inputService.DisableMovementMap();
            _cursorModel.RequestFreeCursor();
        }

        private void CloseWindow() {
            IWindow window = _windowsService.GetWindow(typeof(CustomizationWindow));
            if (window.WindowStatus != WindowStatus.Closed)
                _windowsService.CloseWindow<CustomizationWindow>();

            _inputService.EnableMovementMap();
            _cursorModel.ReleaseFreeCursor();
        }

        private void OnCloseWindowPressed() =>
            _customizationWindowModel.Close();

        private void OnGameFlowStateExited(Type stateType) {
            if (stateType == typeof(SessionGameFlowState))
                _customizationWindowModel.Close();
        }

        private void OnWindowOpenChanged() {
            if (_customizationWindowModel.IsOpen)
                OpenWindow();
            else
                CloseWindow();
        }
    }
}
