using System;
using Features.MvpModule;
using Zenject;

namespace Features.ContractModule.Scripts.UI {
    // The contract's line on the screen for the whole session (a background window like the game HUD).
    public sealed class ContractHudWindow : FocusableWindowBehaviour, IBackgroundWindow, IInitializable, IDisposable {
        public ContractHudWindow(
            IWindowsFactory windowsFactory,
            IWindowsComponentsFinderService windowsComponentsFinderService,
            IWindowsService windowsService,
            IFocusablesService focusablesService)
            : base(windowsFactory, windowsComponentsFinderService, windowsService, focusablesService) { }
    }
}
