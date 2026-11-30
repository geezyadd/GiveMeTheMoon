using System;
using Features.MvpModule;
using Zenject;

namespace Features.ConstellationSearchModule.Scripts.UI {
    // The constellation chart over the screen, for the whole session (a background window like the game HUD).
    public sealed class ConstellationChartWindow : FocusableWindowBehaviour, IBackgroundWindow, IInitializable, IDisposable {
        public ConstellationChartWindow(
            IWindowsFactory windowsFactory,
            IWindowsComponentsFinderService windowsComponentsFinderService,
            IWindowsService windowsService,
            IFocusablesService focusablesService)
            : base(windowsFactory, windowsComponentsFinderService, windowsService, focusablesService) { }
    }
}
