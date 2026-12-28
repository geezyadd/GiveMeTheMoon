using System;
using Features.ConfirmDialogModule;
using Features.InputModule.Realization.Scripts.Generated;
using Features.MvpModule;
using Zenject;

namespace Features.MenuModule.Scripts.RunSlots {
    // Opens and closes the slots window with its model; Esc closes it, unless it answers a question over it.
    public sealed class RunSlotsWindowSystem : IInitializable, IDisposable, ILateTickable {
        private readonly RunSlotsWindowModel _model;
        private readonly IWindowsService _windowsService;
        private readonly IInputService _inputService;
        private readonly IConfirmDialogService _confirmDialog;
        // As it was at the end of the last frame: the same Esc may have just answered the question.
        private bool _wasAsking;

        public RunSlotsWindowSystem(RunSlotsWindowModel model, IWindowsService windowsService, IInputService inputService,
            IConfirmDialogService confirmDialog) {
            _model = model;
            _windowsService = windowsService;
            _inputService = inputService;
            _confirmDialog = confirmDialog;
        }

        public void Initialize() {
            _model.OpenChanged += OnOpenChanged;
            _inputService.CloseWindow.Performed += OnCloseWindowPressed;
        }

        public void Dispose() {
            _model.OpenChanged -= OnOpenChanged;
            _inputService.CloseWindow.Performed -= OnCloseWindowPressed;
        }

        public void LateTick() =>
            _wasAsking = _confirmDialog.IsOpen;

        private void OnCloseWindowPressed() {
            if (_wasAsking == false)
                _model.Close();
        }

        private void OnOpenChanged() {
            if (_model.IsOpen)
                _windowsService.OpenWindow<RunSlotsWindow>();
            else
                _windowsService.CloseWindow<RunSlotsWindow>();
        }
    }
}
