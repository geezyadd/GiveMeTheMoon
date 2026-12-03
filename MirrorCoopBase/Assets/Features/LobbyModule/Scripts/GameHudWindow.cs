using System;
using Features.MvpModule;
using Zenject;

namespace Features.LobbyModule.Scripts {
    public sealed class GameHudWindow : HudWindowBehaviour, IBackgroundWindow, IInitializable, IDisposable {
        public GameHudWindow(
            IWindowsFactory windowsFactory,
            IWindowsComponentsFinderService windowsComponentsFinderService,
            IWindowsService windowsService,
            IFocusablesService focusablesService,
            HudVisibilityModel hudVisibilityModel)
            : base(windowsFactory, windowsComponentsFinderService, windowsService, focusablesService, hudVisibilityModel) { }
    }
}
