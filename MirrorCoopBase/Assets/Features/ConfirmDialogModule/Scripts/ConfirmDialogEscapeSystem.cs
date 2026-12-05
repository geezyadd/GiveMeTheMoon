using System;
using Features.InputModule.Realization.Scripts.Generated;
using Zenject;

namespace Features.ConfirmDialogModule {
    // Esc answers an open confirm dialog with No.
    public sealed class ConfirmDialogEscapeSystem : IInitializable, IDisposable {
        private readonly IInputService _inputService;
        private readonly IConfirmDialogService _confirmDialogService;

        public ConfirmDialogEscapeSystem(IInputService inputService, IConfirmDialogService confirmDialogService) {
            _inputService = inputService;
            _confirmDialogService = confirmDialogService;
        }

        public void Initialize() =>
            _inputService.CloseWindow.Performed += OnCloseWindowPressed;

        public void Dispose() =>
            _inputService.CloseWindow.Performed -= OnCloseWindowPressed;

        private void OnCloseWindowPressed() {
            if (_confirmDialogService.IsOpen)
                _confirmDialogService.Answer(false);
        }
    }
}
