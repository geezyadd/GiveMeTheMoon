using System;
using Features.MvpModule;
using Zenject;

namespace Features.ContractModule.Scripts.UI {
    public sealed class ContractBoardWindow : FocusableWindowBehaviour, IInitializable, IDisposable {
        public ContractBoardWindow(
            IWindowsFactory windowsFactory,
            IWindowsComponentsFinderService windowsComponentsFinderService,
            IWindowsService windowsService,
            IFocusablesService focusablesService)
            : base(windowsFactory, windowsComponentsFinderService, windowsService, focusablesService) { }
    }
}
