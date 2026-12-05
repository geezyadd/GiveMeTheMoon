using System;
using Features.MvpModule;

namespace Features.ConfirmDialogModule {
    public sealed class ConfirmDialogService : IConfirmDialogService {
        private readonly IWindowsService _windowsService;

        public ConfirmDialogService(IWindowsService windowsService) =>
            _windowsService = windowsService;

        public bool IsOpen { get; private set; }
        public ConfirmDialogRequest Current { get; private set; }

        public void Show(ConfirmDialogRequest request) {
            if (IsOpen)
                Answer(false);

            Current = request;
            IsOpen = true;
            _windowsService.OpenWindow<ConfirmDialogWindow>();
        }

        public void Answer(bool isYes) {
            if (IsOpen == false)
                return;

            ConfirmDialogRequest request = Current;
            IsOpen = false;
            Current = default;
            IWindow window = _windowsService.GetWindow(typeof(ConfirmDialogWindow));
            if (window != null && window.WindowStatus != WindowStatus.Closed)
                _windowsService.CloseWindow<ConfirmDialogWindow>();

            Action action = isYes ? request.OnYes : request.OnNo;
            action?.Invoke();
        }
    }
}
