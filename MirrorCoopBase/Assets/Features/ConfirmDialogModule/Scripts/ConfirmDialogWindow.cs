using System;
using Features.MvpModule;
using Features.SettingsModule.UI.Focus;
using Zenject;

namespace Features.ConfirmDialogModule {
    // The confirm dialog's window, opened over everything by IConfirmDialogService.
    public sealed class ConfirmDialogWindow : FocusableWindowBehaviour, IInitializable, IDisposable {
        public ConfirmDialogWindow(
            IWindowsFactory windowsFactory,
            IWindowsComponentsFinderService windowsComponentsFinderService,
            IWindowsService windowsService,
            IFocusablesService focusablesService)
            : base(windowsFactory, windowsComponentsFinderService, windowsService, focusablesService) { }

        protected override void OnBecomeFocusable() =>
            DefaultElementSelection.Select(FocusableElements);
    }
}
