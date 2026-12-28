using System;
using Features.CameraModule.Scripts.Models;
using Features.GameFlowStateMachineModule.Scripts;
using Features.GameFlowStateMachineModule.Scripts.States;
using Features.InputModule.Realization.Scripts.Generated;
using Features.MvpModule;
using Zenject;

namespace Features.PlaneModule.Yellow.Note {
    // Shows the window with the note while its model is open: the cursor is free and the local player's movement and
    // look are off meanwhile. Esc and the end of the session close it.
    public sealed class YellowPlaneNoteWindowSystem : IInitializable, IDisposable {
        private readonly IInputService _inputService;
        private readonly IWindowsService _windowsService;
        private readonly IGameFlowStateMachineService _gameFlowStateMachineService;
        private readonly YellowPlaneNoteWindowModel _window;
        private readonly CursorModel _cursorModel;

        public YellowPlaneNoteWindowSystem(
            IInputService inputService,
            IWindowsService windowsService,
            IGameFlowStateMachineService gameFlowStateMachineService,
            YellowPlaneNoteWindowModel window,
            CursorModel cursorModel) {
            _inputService = inputService;
            _windowsService = windowsService;
            _gameFlowStateMachineService = gameFlowStateMachineService;
            _window = window;
            _cursorModel = cursorModel;
        }

        public void Initialize() {
            _inputService.CloseWindow.Performed += OnCloseWindowPressed;
            _gameFlowStateMachineService.StateExited += OnGameFlowStateExited;
            _window.OnOpenChanged += OnWindowOpenChanged;
        }

        public void Dispose() {
            _inputService.CloseWindow.Performed -= OnCloseWindowPressed;
            _gameFlowStateMachineService.StateExited -= OnGameFlowStateExited;
            _window.OnOpenChanged -= OnWindowOpenChanged;
            _window.Close();
        }

        private void OpenWindow() {
            _windowsService.OpenWindow<YellowPlaneNoteWindow>();
            _inputService.DisableMovementMap();
            _cursorModel.RequestFreeCursor();
        }

        private void CloseWindow() {
            IWindow shown = _windowsService.GetWindow(typeof(YellowPlaneNoteWindow));
            if (shown.WindowStatus != WindowStatus.Closed)
                _windowsService.CloseWindow<YellowPlaneNoteWindow>();

            _inputService.EnableMovementMap();
            _cursorModel.ReleaseFreeCursor();
        }

        private void OnCloseWindowPressed() =>
            _window.Close();

        private void OnGameFlowStateExited(Type stateType) {
            if (stateType == typeof(SessionGameFlowState))
                _window.Close();
        }

        private void OnWindowOpenChanged() {
            if (_window.IsOpen)
                OpenWindow();
            else
                CloseWindow();
        }
    }
}
