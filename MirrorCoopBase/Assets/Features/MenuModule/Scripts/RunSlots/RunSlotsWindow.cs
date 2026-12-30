using System;
using Features.MvpModule;
using Features.SettingsModule.UI.Focus;
using Zenject;

namespace Features.MenuModule.Scripts.RunSlots {
    // The save slots, opened over the main menu by its Host button: which run the session plays.
    public sealed class RunSlotsWindow : FocusableWindowBehaviour, IInitializable, IDisposable {
        public RunSlotsWindow(
            IWindowsFactory windowsFactory,
            IWindowsComponentsFinderService windowsComponentsFinderService,
            IWindowsService windowsService,
            IFocusablesService focusablesService)
            : base(windowsFactory, windowsComponentsFinderService, windowsService, focusablesService) { }

        protected override void OnBecomeFocusable() =>
            DefaultElementSelection.Select(FocusableElements);
    }
}
