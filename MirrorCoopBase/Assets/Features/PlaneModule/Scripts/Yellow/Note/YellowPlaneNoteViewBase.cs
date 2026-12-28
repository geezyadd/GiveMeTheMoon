using System;
using Features.MvpModule;

namespace Features.PlaneModule.Yellow.Note {
    public abstract class YellowPlaneNoteViewBase : ViewBehaviour {
        public event Action OnCloseClicked;

        protected void InvokeCloseClicked() =>
            OnCloseClicked?.Invoke();
    }
}
