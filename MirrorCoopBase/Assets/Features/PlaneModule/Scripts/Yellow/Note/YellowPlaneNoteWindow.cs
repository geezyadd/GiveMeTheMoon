using System;
using Features.MvpModule;
using Zenject;

namespace Features.PlaneModule.Yellow.Note {
    // The window with the note's picture.
    public sealed class YellowPlaneNoteWindow : FocusableWindowBehaviour, IInitializable, IDisposable {
        public YellowPlaneNoteWindow(
            IWindowsFactory windowsFactory,
            IWindowsComponentsFinderService windowsComponentsFinderService,
            IWindowsService windowsService,
            IFocusablesService focusablesService)
            : base(windowsFactory, windowsComponentsFinderService, windowsService, focusablesService) { }
    }
}
