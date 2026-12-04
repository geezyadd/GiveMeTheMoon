using System;
using Features.MvpModule;
using Features.SettingsModule.UI.Focus;
using Zenject;

namespace Features.CustomizationModule.Scripts.UI {
    // The mirror's window: the hero's skin and suit colours.
    public sealed class CustomizationWindow : FocusableWindowBehaviour, IInitializable, IDisposable {
        public CustomizationWindow(
            IWindowsFactory windowsFactory,
            IWindowsComponentsFinderService windowsComponentsFinderService,
            IWindowsService windowsService,
            IFocusablesService focusablesService)
            : base(windowsFactory, windowsComponentsFinderService, windowsService, focusablesService) { }

        protected override void OnBecomeFocusable() =>
            DefaultElementSelection.Select(FocusableElements);
    }
}
